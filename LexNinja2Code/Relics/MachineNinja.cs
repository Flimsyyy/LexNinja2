using System.Collections.Generic;
using System.Threading.Tasks;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Extensions;
using LexNinja2.LexNinja2Code.Api.Relics;
using LexNinja2.LexNinja2Code.Singleton;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace LexNinja2.LexNinja2Code.Relics;

public class MachineNinja : LexNinja2Relic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override string PackedIconPath => "MachineNinja.png".RelicImagePath();
    protected override string PackedIconOutlinePath => "/outline/MachineNinja.png".RelicImagePath();
    protected override string BigIconPath => "MachineNinja.png".BigRelicImagePath();

    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        if (!CanTrigger(card))
        {
            return playCount;
        }

        Flash();
        NinjaAudio.PlaySfx(NinjaAudioPaths.Machine, 0.7f);
        return playCount + 1;
    }

    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> creatures,
        ICombatState combatState
    )
    {
        if (side != Owner.Creature.Side)
        {
            return Task.CompletedTask;
        }
        Status = RelicStatus.Active;
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!CanTrigger(cardPlay.Card))
        {
            return Task.CompletedTask;
        }
        Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
        Status = RelicStatus.Active;
        return Task.CompletedTask;
    }

    private bool CanTrigger(CardModel card)
    {
        return card.Owner == Owner
            && Status == RelicStatus.Active
            && ScienceSingleton.HasScienceKeyword(card);
    }
}
