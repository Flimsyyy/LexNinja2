using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Cards;
using LexNinja2.LexNinja2Code.Api.DynamicVars;
using LexNinja2.LexNinja2Code.Api.Extensions;
using LexNinja2.LexNinja2Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace LexNinja2.LexNinja2Code.Cards.Uncommons;

public class GoodNight() : LexNinja2Card(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    private const string HealAmount = "HealAmount";
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [
            new LexKelaVar(3),
            new PowerVar<GoodNightPower>(1),
            new CalculationBaseVar(0),
            new CalculationExtraVar(1),
            new CalculatedVar(HealAmount).WithMultiplier(
                (card, _) => HealRestSiteOption.GetHealAmount(card.Owner)
            ),
        ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        NinjaAudio.PlaySfx("res://LexNinja2/audio/GoodNight.mp3");
        await CommonActions.ApplySelf<GoodNightPower>(choiceContext, this);
        await LexKela.Gain(this);
        PlayerCmd.EndTurn(Owner, false);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.LexKela().UpgradeValueBy(2);
    }

    public override string CustomPortraitPath => $"GoodNight_p.png".BigCardImagePath();
    public override string PortraitPath => $"GoodNight.png".CardImagePath();
    public override string BetaPortraitPath => $"beta/GoodNight.png".CardImagePath();
}
