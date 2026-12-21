using System.Threading.Tasks;
using LexNinja2.LexNinja2Code.Api;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Models;

namespace LexNinja2.LexNinja2Code.Singleton;

[RegisterSingleton]
public class ScienceSingleton()
    : HookedSingletonModel(HookType.Combat),
        ISecondaryResourceHookListener
{
    public override bool TryModifyEnergyCostInCombat(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost
    )
    {
        var player = card.Owner;
        if (!card.Keywords.Contains(NinjaKeyword.Science))
        {
            modifiedCost = originalCost;
            return false;
        }
        modifiedCost = originalCost - LexKela.Get(player);
        card.InvokeEnergyCostChanged();
        return true;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (!card.Keywords.Contains(NinjaKeyword.Science))
        {
            return;
        }
        await LexKela.Spend(card.Owner, 1, card);
    }

    // public Task AfterSecondaryResourceChanged(SecondaryResourceChangeContext context)
    // {
    //     if (context.Definition.Id == LexKela.Id)
    //     {
    //         RefreshScienceCostDisplays(context.Player);
    //     }
    //     return Task.CompletedTask;
    // }
    //
    // public Task AfterSecondaryResourceReset(SecondaryResourceChangeContext context)
    // {
    //     if (context.Definition.Id == LexKela.Id)
    //     {
    //         RefreshScienceCostDisplays(context.Player);
    //     }
    //     return Task.CompletedTask;
    // }
    //
    // private static void RefreshScienceCostDisplays(Player player)
    // {
    //     var combatState = player.PlayerCombatState;
    //     if (combatState == null)
    //     {
    //         return;
    //     }
    //
    //     foreach (var card in combatState.Hand.Cards)
    //     {
    //         if (card.Keywords.Contains(NinjaKeyword.Science))
    //         {
    //             card.InvokeEnergyCostChanged();
    //         }
    //     }
    // }
}
