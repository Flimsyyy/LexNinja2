using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Cards;
using LexNinja2.LexNinja2Code.Api.DynamicVars;
using LexNinja2.LexNinja2Code.Api.Extensions;
using LexNinja2.LexNinja2Code.Api.Interface;
using LexNinja2.LexNinja2Code.Api.Powers;
using LexNinja2.LexNinja2Code.Cards.Tokens;
using LexNinja2.LexNinja2Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace LexNinja2.LexNinja2Code.Cards.Uncommons;

public class LanBladeCutting()
    : LexNinja2NinjutsuCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self),
        ISecondAmountPowerUpgradeProvider
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new NinjutsuVar(1), new PowerVar<LanBladePower>(1)];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromCard<LanBlade>(IsUpgraded)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [NinjaKeyword.Blade];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        NinjaAudio.PlaySfx("res://LexNinja2/audio/LanBladeCutting.mp3");
        await CommonActions.ApplySelf<LanBladePower>(choiceContext, this);

        if (!Ninjutsu(play))
        {
            return;
        }
        CardModel card = CombatState!.CreateCard<LanBlade>(Owner);
        if (IsUpgraded)
        {
            CardCmd.Upgrade(card);
        }
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
    }

    public bool TryUpgradeSecondAmount(SecondAmountPower power)
    {
        if (power is not LanBladePower lanBladePower)
            return false;
        if (IsUpgraded)
        {
            lanBladePower.UpgradeUpgradedLanBladeValue(1);
        }
        else
        {
            lanBladePower.UpgradeBaseLanBladeValue(1);
        }
        return true;
    }

    public override string CustomPortraitPath => $"LanBladeCutting_p.png".BigCardImagePath();
    public override string PortraitPath => $"LanBladeCutting.png".CardImagePath();
    public override string BetaPortraitPath => $"beta/LanBladeCutting.png".CardImagePath();
}
