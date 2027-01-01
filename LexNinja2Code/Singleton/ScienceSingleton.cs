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
        if (!HasScienceKeyword(card))
        {
            modifiedCost = originalCost;
            return false;
        }
        modifiedCost = originalCost - LexKela.Get(player);
        return true;
    }

    public Task AfterSecondaryResourceChanged(SecondaryResourceChangeContext context)
    {
        if (context.Definition.Id != LexKela.Id)
        {
            return Task.CompletedTask;
        }
        foreach (var card in PileType.Hand.GetPile(context.Player).Cards)
        {
            if (HasScienceKeyword(card))
            {
                card.InvokeEnergyCostChanged();
            }
        }
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (!HasScienceKeyword(card))
        {
            return;
        }
        await LexKela.Spend(card.Owner, 1, card);
    }

    internal static bool HasScienceKeyword(CardModel card)
    {
        return card.GetKeywordsWithSources(KeywordSources.Local).Contains(NinjaKeyword.Science);
    }
}
