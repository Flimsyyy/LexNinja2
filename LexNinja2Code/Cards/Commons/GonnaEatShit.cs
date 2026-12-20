using System.Collections.Generic;
using System.Threading.Tasks;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Cards;
using LexNinja2.LexNinja2Code.Api.DynamicVars;
using LexNinja2.LexNinja2Code.Api.Extensions;
using LexNinja2.LexNinja2Code.Api.Interface;
using LexNinja2.LexNinja2Code.Api.Powers;
using LexNinja2.LexNinja2Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace LexNinja2.LexNinja2Code.Cards.Commons;

public class GonnaEatShit()
    : LexNinja2Card(0, CardType.Attack, CardRarity.Common, TargetType.Self),
        ISecondAmountPowerUpgradeProvider
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [
            new DamageVar(3, ValueProp.Move | ValueProp.Unblockable),
            new LexKelaVar(NinjaHelper.GetValueByChallengeMode(3, 2)),
            new EnergyVar(1),
        ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        NinjaAudio.PlaySfx("res://LexNinja2/audio/GonnaEatShit.mp3");
        await NinjaAnim.TriggerCastAnim(this);
        await CreatureCmd.Damage(
            choiceContext,
            Owner.Creature,
            DynamicVars.Damage.BaseValue,
            ValueProp.Move | ValueProp.Unblockable,
            Owner.Creature,
            this,
            play
        );
        if (!NinjaConfig.IsChallengeMode())
        {
            await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
            await LexKela.Gain(this);
        }

        await PowerCmd.Apply<ShitPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars.LexKela().BaseValue,
            Owner.Creature,
            this
        );
    }

    public bool TryUpgradeSecondAmount(SecondAmountPower power)
    {
        if (power is not ShitPower)
            return false;
        power.UpgradeSecondAmount(1);
        return true;
    }

    protected override void OnUpgrade()
    {
        DynamicVars.LexKela().UpgradeValueBy(NinjaHelper.GetValueByChallengeMode(2, 1));
    }

    public override string CustomPortraitPath => $"GonnaEatShit_p.png".BigCardImagePath();
    public override string PortraitPath => $"GonnaEatShit.png".CardImagePath();
    public override string BetaPortraitPath => $"beta/GonnaEatShit.png".CardImagePath();
}
