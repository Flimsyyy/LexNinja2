using System.Collections.Generic;
using System.Threading.Tasks;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace LexNinja2.LexNinja2Code.Powers;

public class PeaShooter : LexNinja2Power
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(2, ValueProp.Unpowered)];

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants
    )
    {
        if (side != CombatSide.Player)
        {
            return;
        }
        Flash();
        NinjaAudio.PlaySfx(NinjaAudioPaths.ShootOnThis);
        var command = new AttackCommand(DynamicVars.Damage.BaseValue)
            .Unpowered()
            .WithHitCount(Amount);
        command.Attacker = Owner;
        command.ModelSource = this;
        command._attackerAnimName = "Attack";
        if (Owner.Player != null)
        {
            command._attackerAnimDelay = Owner.Player.Character.AttackAnimDelay;
        }
        command.TargetingRandomOpponents(CombatState);
        await command.Execute(choiceContext);
    }
}
