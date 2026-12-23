using System.Threading.Tasks;
using LexNinja2.LexNinja2Code.Api.Interface;
using MegaCrit.Sts2.Core.Entities.RestSite;
using STS2RitsuLib.Patching.Models;

namespace LexNinja2.LexNinja2Code.Api.Patches;

internal sealed class HealRestSiteOptionOnSelectPatch : IPatchMethod
{
    public static string PatchId => "lexninja2_heal_rest_site_option_on_select";

    public static string Description => "Play sfx after HealRestSiteOption.OnSelect finishes";

    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
        [new(typeof(HealRestSiteOption), nameof(HealRestSiteOption.OnSelect))];

    private static void Postfix(HealRestSiteOption __instance, ref Task<bool> __result)
    {
        __result = RunAfterSelect(__instance, __result);
    }

    private static async Task<bool> RunAfterSelect(HealRestSiteOption option, Task<bool> original)
    {
        var result = await original;
        if (option.Owner.Character is ILexKelaPlayer)
        {
            NinjaAudio.PlaySfx(NinjaAudioPaths.GoodNight);
        }
        return result;
    }
}
