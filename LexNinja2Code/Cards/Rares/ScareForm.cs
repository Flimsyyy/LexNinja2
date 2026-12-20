using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Extensions;
using BaseLib.Utils;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Cards;
using LexNinja2.LexNinja2Code.Api.DynamicVars;
using LexNinja2.LexNinja2Code.Api.Extensions;
using LexNinja2.LexNinja2Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace LexNinja2.LexNinja2Code.Cards.Rares;

public class ScareForm()
    : LexNinja2NinjutsuCard(3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<ScarePower>(1), new NinjutsuVar(0)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        NinjaAudio.PlaySfx("res://LexNinja2/audio/pick.mp3");
        await CommonActions.ApplySelf<ScarePower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<ScarePower>().UpgradeValueBy(1);
    }

    public override string CustomPortraitPath => $"ScareForm_p.png".BigCardImagePath();
    public override string PortraitPath => $"ScareForm.png".CardImagePath();
    public override string BetaPortraitPath => $"beta/ScareForm.png".CardImagePath();
}
