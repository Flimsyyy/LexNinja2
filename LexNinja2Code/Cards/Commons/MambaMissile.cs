using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Cards;
using LexNinja2.LexNinja2Code.Api.Extensions;
using LexNinja2.LexNinja2Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace LexNinja2.LexNinja2Code.Cards.Commons;

public class MambaMissile()
    : LexNinja2Card(3, CardType.Attack, CardRarity.Common, TargetType.RandomEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(3, ValueProp.Move), new RepeatVar(5)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [NinjaKeyword.Science];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [LexKela.HoverTip()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        NinjaAudio.PlaySfx(NinjaAudioPaths.MambaMissile, 1.5f);
        await Cmd.Wait(0.5f);
        var command = await CommonActions
            .CardAttack(
                this,
                play,
                hitCount: DynamicVars.Repeat.IntValue,
                vfx: "vfx/vfx_rock_shatter",
                tmpSfx: "blunt_attack.mp3"
            )
            .WithHitVfxSpawnedAtBase()
            .Execute(choiceContext);

        var hitTargets = command.Results.SelectMany(resultList =>
            resultList.Select(result => result.Receiver)
        );
        foreach (var enemy in hitTargets)
        {
            if (!enemy.IsAlive)
            {
                continue;
            }
            if (enemy.HasPower<SoarPower>())
            {
                await PowerCmd.Remove<SoarPower>(enemy);
                MambaOut();
            }
            if (enemy.HasPower<FlutterPower>())
            {
                MambaOut();
            }
        }

        var owner = Owner.Creature;
        if (owner.HasPower<NinjaFlightPower>())
        {
            await PowerCmd.Remove<NinjaFlightPower>(owner);
            MambaOut();
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Repeat.UpgradeValueBy(1);
    }

    private void MambaOut()
    {
        TalkCmd.Play(
            new LocString("cards", "LEX_NINJA2_CARD_MAMBA_MISSILE.mamba_out"),
            Owner.Creature,
            VfxColor.Black,
            VfxDuration.Standard
        );
        NinjaAudio.PlaySfx(NinjaAudioPaths.MambaOut);
    }

    public override string CustomPortraitPath => "MambaMissile_p.png".BigCardImagePath();
    public override string PortraitPath => "MambaMissile.png".CardImagePath();
    public override string BetaPortraitPath => "beta/MambaMissile.png".CardImagePath();

    public override async Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature? dealer,
        DamageResult result,
        ValueProp props,
        Creature target,
        CardModel? cardSource
    )
    {
        if (dealer != Owner.Creature || cardSource != this)
        {
            return;
        }
        NinjaAudio.PlaySfx(NinjaAudioPaths.Man, 0.5f);
    }
}
