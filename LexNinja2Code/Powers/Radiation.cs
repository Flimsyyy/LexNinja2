using System.Collections.Generic;
using System.Threading.Tasks;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Extensions;
using LexNinja2.LexNinja2Code.Api.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace LexNinja2.LexNinja2Code.Powers;

public class Radiation : LexNinja2Power
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new("dian", 0)];

    public override string CustomIconPath => "Radiation32.png".PowerImagePath();
    public override string? CustomBigIconPath => "Radiation84.png".BigPowerImagePath();

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState
    )
    {
        if (side != this.Owner.Side)
            return;
        Flash();
        var radiation = (decimal)Owner.MaxHp * Amount / 100;
        await NinjaCompatibility.LoseMaxHp(
            new ThrowingPlayerChoiceContext(),
            Owner,
            radiation,
            null
        );
    }

    private decimal CalculateMaxHp()
    {
        DynamicVars["dian"].BaseValue = 25 * Amount;
        return DynamicVars["dian"].BaseValue;
    }
}
