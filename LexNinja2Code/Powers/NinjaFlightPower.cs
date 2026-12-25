using System.Collections.Generic;
using System.Threading.Tasks;
using LexNinja2.LexNinja2Code.Api.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace LexNinja2.LexNinja2Code.Powers;

public class NinjaFlightPower : LexNinja2Power
{
    private const string Multiplicative = "Multiplicative";
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override object InitInternalData() => new Data();

    public override int DisplayAmount => Amount - GetInternalData<Data>().DamageReceived;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new(Multiplicative, 50)];

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay
    )
    {
        var baseDamage = base.ModifyDamageMultiplicative(
            target,
            amount,
            props,
            dealer,
            cardSource,
            cardPlay
        );
        if (!props.IsPoweredAttack() || target != Owner)
        {
            return baseDamage;
        }

        return DynamicVars[Multiplicative].BaseValue / 100;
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
        if (target != Owner || !props.IsPoweredAttack() || result.UnblockedDamage == 0)
        {
            return;
        }
        var data = GetInternalData<Data>();
        data.DamageReceived++;
        if (data.DamageReceived != Amount)
        {
            InvokeDisplayAmountChanged();
            return;
        }

        await PowerCmd.Remove(this);
    }

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner)
        {
            return Task.CompletedTask;
        }
        GetInternalData<Data>().DamageReceived = 0;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    private class Data
    {
        public int DamageReceived;
    }

#pragma warning disable RITSU013
    public override string CustomIconPath => "res://images/packed/modifiers/flight.png";
    public override string CustomBigIconPath => "res://images/packed/modifiers/flight.png";
#pragma warning restore RITSU013
}
