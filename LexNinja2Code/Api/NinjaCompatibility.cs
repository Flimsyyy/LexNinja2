using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.TestSupport;

namespace LexNinja2.LexNinja2Code.Api;

// Bridges the game APIs that differ between 0.111.x and 0.114.x. Everything version specific is looked
// up by reflection at runtime, so one assembly serves both versions.
public static class NinjaCompatibility
{
    private const BindingFlags StaticLookup = BindingFlags.Public | BindingFlags.Static;
    private const BindingFlags InstanceLookup = BindingFlags.Public | BindingFlags.Instance;

    private static readonly Lazy<MethodInfo?> LoseMaxHpByCard = new(() =>
        typeof(CreatureCmd).GetMethod(
            "LoseMaxHp",
            StaticLookup,
            null,
            [typeof(PlayerChoiceContext), typeof(Creature), typeof(decimal), typeof(CardModel)],
            null
        )
    );

    private static readonly Lazy<MethodInfo?> LoseMaxHpByFlag = new(() =>
        typeof(CreatureCmd).GetMethod(
            "LoseMaxHp",
            StaticLookup,
            null,
            [typeof(PlayerChoiceContext), typeof(Creature), typeof(decimal), typeof(bool)],
            null
        )
    );

    private static readonly Lazy<PropertyInfo?> CardSelectorStack = new(() =>
        typeof(RunManager).GetProperty("CardSelectorStack", InstanceLookup)
    );

    private static readonly Lazy<MethodInfo?> LegacyPushSelector = new(() =>
        typeof(CardSelectCmd)
            .GetMethods(StaticLookup)
            .FirstOrDefault(m =>
                m.Name == "PushSelector"
                && m.GetParameters() is { Length: > 0 } parameters
                && parameters[0].ParameterType == typeof(ICardSelector)
            )
    );

    // 0.114 gave these two a trailing `bool forceIfDead = false`, so the 0.111 signatures are gone.
    private static readonly Lazy<MethodInfo?> PlayOnCreatureCenterMethod = new(() =>
        FindStaticWithOptionalTail(
            typeof(VfxCmd),
            nameof(VfxCmd.PlayOnCreatureCenter),
            typeof(Creature),
            typeof(string)
        )
    );

    private static readonly Lazy<MethodInfo?> PlayOnCreatureMethod = new(() =>
        FindStaticWithOptionalTail(
            typeof(VfxCmd),
            nameof(VfxCmd.PlayOnCreature),
            typeof(Creature),
            typeof(string)
        )
    );

    public static Task LoseMaxHp(
        PlayerChoiceContext choiceContext,
        Creature creature,
        decimal amount,
        CardModel? cardSource
    )
    {
        if (LoseMaxHpByCard.Value is { } byCard)
        {
            return (Task)
                byCard.Invoke(
                    null,
                    BindArguments(byCard, choiceContext, creature, amount, cardSource)
                )!;
        }

        if (LoseMaxHpByFlag.Value is { } byFlag)
        {
            return (Task)
                byFlag.Invoke(
                    null,
                    BindArguments(byFlag, choiceContext, creature, amount, cardSource != null)
                )!;
        }

        throw new MissingMethodException(
            "CreatureCmd.LoseMaxHp: no overload on this game version."
        );
    }

    public static IDisposable PushSelector(Player player, ICardSelector selector)
    {
        if (CardSelectorStack.Value?.GetValue(RunManager.Instance) is { } stack)
        {
            var push =
                stack
                    .GetType()
                    .GetMethod(
                        "PushSelector",
                        InstanceLookup,
                        null,
                        [typeof(Player), typeof(ICardSelector)],
                        null
                    )
                ?? throw new MissingMethodException(
                    $"{stack.GetType().Name}.PushSelector(Player, ICardSelector) not found."
                );
            return (IDisposable)push.Invoke(stack, BindArguments(push, player, selector))!;
        }

        if (LegacyPushSelector.Value is { } legacyPush)
        {
            // 0.111 also takes a bool localOnly; reflection does not fill optional parameters.
            return (IDisposable)legacyPush.Invoke(null, BindArguments(legacyPush, selector))!;
        }

        throw new MissingMethodException("No card selector stack on this game version.");
    }

    public static void PlayOnCreatureCenter(Creature target, string path) =>
        InvokeVfx(PlayOnCreatureCenterMethod, nameof(PlayOnCreatureCenter), target, path);

    public static void PlayOnCreature(Creature target, string path) =>
        InvokeVfx(PlayOnCreatureMethod, nameof(PlayOnCreature), target, path);

    private static void InvokeVfx(
        Lazy<MethodInfo?> method,
        string name,
        Creature target,
        string path
    )
    {
        var resolved =
            method.Value
            ?? throw new MissingMethodException($"VfxCmd.{name} not found on this game version.");
        resolved.Invoke(null, BindArguments(resolved, target, path));
    }

    /// <summary>
    /// 找同名静态方法：前几个参数与旧签名一致，其余参数都有默认值（新版本在尾部追加的那种）。
    /// 这样同一份代码在“旧签名”和“新签名”两个版本上都能拿到正确的方法。
    /// </summary>
    private static MethodInfo? FindStaticWithOptionalTail(
        Type type,
        string name,
        params Type[] leadingTypes
    ) =>
        type.GetMethods(StaticLookup)
            .Where(m => m.Name == name)
            .Where(m =>
                m.GetParameters() is { } parameters
                && parameters.Length >= leadingTypes.Length
                && parameters
                    .Take(leadingTypes.Length)
                    .Select(p => p.ParameterType)
                    .SequenceEqual(leadingTypes)
                && parameters.Skip(leadingTypes.Length).All(p => p.IsOptional || p.HasDefaultValue)
            )
            .OrderBy(m => m.GetParameters().Length)
            .FirstOrDefault();

    private static object?[] BindArguments(MethodBase method, params object?[] supplied)
    {
        var parameters = method.GetParameters();
        var arguments = new object?[parameters.Length];
        for (var i = 0; i < parameters.Length; i++)
        {
            arguments[i] =
                i < supplied.Length ? supplied[i]
                : parameters[i].HasDefaultValue ? parameters[i].DefaultValue
                : Type.Missing;
        }
        return arguments;
    }
}
