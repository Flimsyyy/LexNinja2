using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Cards;
using LexNinja2.LexNinja2Code.Api.DynamicVars;
using LexNinja2.LexNinja2Code.Api.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LexNinja2.LexNinja2Code.Cards.Uncommons;

public class BlackDragonHand()
    : LexNinja2NinjutsuCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [
            new HpLossVar(NinjaHelper.GetValueByChallengeMode(3, 2)),
            new NinjutsuVar(NinjaHelper.GetValueByChallengeMode(4, 2)),
            new PowerVar<WeakPower>(2),
        ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<IntangiblePower>(), HoverTipFactory.FromPower<WeakPower>()];
    public override bool CanBeGeneratedInCombat => false;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Ethereal, NinjaKeyword.Hand, CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        NinjaAudio.PlaySfx("res://LexNinja2/audio/BlackDragonHand.mp3");
        await CommonActions.Apply<WeakPower>(choiceContext, this, play);
        if (play.Target!.HasPower<IntangiblePower>())
        {
            await PowerCmd.Remove<IntangiblePower>(play.Target);
        }

        if (!Ninjutsu(play))
        {
            return;
        }
        NinjaCompatibility.PlayOnCreatureCenter(play.Target, "vfx/vfx_attack_lightning");
        SfxCmd.Play("lightning_orb_evoke.mp3");
        await NinjaCompatibility.LoseMaxHp(
            choiceContext,
            play.Target,
            DynamicVars.HpLoss.BaseValue,
            this
        );
        await CreatureCmd.GainMaxHp(Owner.Creature, DynamicVars.HpLoss.BaseValue);
    }

    protected override void OnUpgrade()
    {
        if (NinjaConfig.IsChallengeMode())
        {
            UpgradeNinjutsuValueBy(-1);
        }
        else
        {
            DynamicVars.HpLoss.UpgradeValueBy(1);
        }
    }

    public override string CustomPortraitPath => $"BlackDragonHand_p.png".BigCardImagePath();
    public override string PortraitPath => $"BlackDragonHand.png".CardImagePath();
    public override string BetaPortraitPath => $"beta/BlackDragonHand.png".CardImagePath();
}
