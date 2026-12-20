using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Cards;
using LexNinja2.LexNinja2Code.Api.DynamicVars;
using LexNinja2.LexNinja2Code.Api.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace LexNinja2.LexNinja2Code.Cards.Uncommons;

public class DarknessCrawl()
    : LexNinja2Card(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override bool HasEnergyCostX => true;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(5, ValueProp.Move), new LexKelaVar(1)];
    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        NinjaAudio.PlaySfx("res://LexNinja2/audio/DarknessCrawl.mp3");
        await NinjaAnim.TriggerCastAnim(this);
        var evokeCount = ResolveEnergyXValue();
        if (!NinjaConfig.IsChallengeMode() && IsUpgraded)
            evokeCount++;
        for (var i = 0; i < evokeCount; ++i)
        {
            NinjaAudio.PlaySfx("res://LexNinja2/audio/Crawl.mp3");
            await CommonActions.CardBlock(this, play);
            await LexKela.Gain(this);
        }
    }

    protected override void OnUpgrade()
    {
        if (NinjaConfig.IsChallengeMode())
        {
            DynamicVars.Block.UpgradeValueBy(2);
        }
    }

    public override string CustomPortraitPath => $"DarknessCrawl_p.png".BigCardImagePath();
    public override string PortraitPath => $"DarknessCrawl.png".CardImagePath();
    public override string BetaPortraitPath => $"beta/DarknessCrawl.png".CardImagePath();
}
