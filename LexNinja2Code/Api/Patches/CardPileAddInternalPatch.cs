using LexNinja2.LexNinja2Code.Api.DynamicVars;
using LexNinja2.LexNinja2Code.Api.Interface;
using LexNinja2.LexNinja2Code.Singleton;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Patching.Models;

namespace LexNinja2.LexNinja2Code.Api.Patches;

/// <summary>
/// 非 LexKela 角色获得 Science 牌、LexKelaVar 牌或 NinjutsuVar 牌时，
/// 激活该玩家的 LexKela，并刷新战斗界面以显示蕾克拉图标。
/// </summary>
internal sealed class CardPileAddInternalPatch : IPatchMethod
{
    public static string PatchId => "lexninja2_card_pile_add_internal";

    public static string Description =>
        "Activate LexKela for non-LexKela players when a LexKela-related card enters a combat pile";

    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
        [
            new ModPatchTarget(
                typeof(CardPile),
                nameof(CardPile.AddInternal),
                [typeof(CardModel), typeof(int), typeof(bool)]
            ),
        ];

    private static void Postfix(CardPile __instance, CardModel card)
    {
        if (!__instance.IsCombatPile || !CombatManager.Instance.IsInProgress)
        {
            return;
        }

        var owner = card.Owner;
        if (owner.Character is ILexKelaPlayer)
        {
            return;
        }

        if (
            !card.Keywords.Contains(NinjaKeyword.Science)
            && !card.DynamicVars.ContainsKey(LexKelaVar.Key)
            && !card.DynamicVars.ContainsKey(NinjutsuVar.Key)
        )
        {
            return;
        }

        LexKelaSingleton.Activate(owner);

        if (!LocalContext.IsMe(owner))
        {
            return;
        }

        var combatUi = NCombatRoom.Instance?.Ui;
        if (combatUi != null)
        {
            SecondaryResourceUiRuntime.UpdateCombatUi(combatUi, owner);
        }
    }
}
