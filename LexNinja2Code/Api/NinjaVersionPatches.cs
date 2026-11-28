using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using GetPeopleTaxCard = LexNinja2.LexNinja2Code.Cards.Rares.GetPeopleTax;
using NinjaCharacter = LexNinja2.LexNinja2Code.Character.LexNinja2;

namespace LexNinja2.LexNinja2Code.Api;

// Applies the 0.114-only members that cannot be overridden by code that also compiles for 0.111:
// CardModel.IsAllowedInBlitz and CharacterModel.DreadNameColor. Nothing is patched on 0.111.
public static class NinjaVersionPatches
{
    private static readonly Color DreadNameColor = new("757575");

    public static void Apply(Harmony harmony)
    {
        if (AccessTools.PropertyGetter(typeof(CardModel), "IsAllowedInBlitz") is { } allowedInBlitz)
        {
            harmony.Patch(
                allowedInBlitz,
                postfix: new HarmonyMethod(
                    typeof(NinjaVersionPatches),
                    nameof(BlockGetPeopleTaxInBlitz)
                )
            );
        }

        if (
            AccessTools.PropertyGetter(typeof(CharacterModel), "DreadNameColor") is
            { } dreadNameColor
        )
        {
            harmony.Patch(
                dreadNameColor,
                postfix: new HarmonyMethod(typeof(NinjaVersionPatches), nameof(ApplyDreadNameColor))
            );
        }
    }

    private static void BlockGetPeopleTaxInBlitz(CardModel __instance, ref bool __result)
    {
        if (__instance is GetPeopleTaxCard)
        {
            __result = false;
        }
    }

    private static void ApplyDreadNameColor(CharacterModel __instance, ref Color __result)
    {
        if (__instance is NinjaCharacter)
        {
            __result = DreadNameColor;
        }
    }
}
