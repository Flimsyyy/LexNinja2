using System.Collections.Generic;
using System.Threading.Tasks;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Extensions;
using LexNinja2.LexNinja2Code.Api.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace LexNinja2.LexNinja2Code.Powers;

public class SealPower : LexNinja2Power
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomIconPath => "SealPower32.png".PowerImagePath();
    public override string? CustomBigIconPath => "SealPower84.png".BigPowerImagePath();

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> creatures
    )
    {
        if (side != Owner.Side)
        {
            return;
        }
        Flash();
        NinjaAudio.PlaySfx("res://LexNinja2/audio/SouthCrossSeal.wav");
        await CreatureCmd.Stun(Owner);
        await CreatureCmd.GainBlock(Owner, 50, ValueProp.Unpowered, null);
        await PowerCmd.Decrement(this);
    }

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource
    )
    {
        if (target == Owner && result.UnblockedDamage != 0)
        {
            // Creature creature = dealer;
            // if (dealer.Monster is Osty)
            // {
            //     creature = dealer.PetOwner.Creature;
            // }
            // if (creature.Player != null||props.IsPoweredAttack())
            // {
            Flash();
            await PowerCmd.Remove(this);
            // }
        }
    }
}
