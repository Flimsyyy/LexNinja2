using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Extensions;
using BaseLib.Utils;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Cards;
using LexNinja2.LexNinja2Code.Api.Extensions;
using LexNinja2.LexNinja2Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace LexNinja2.LexNinja2Code.Cards.Rares;

public class NuclearDragon() : LexNinja2Card(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<NuclearDragonPower>(4)];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [LexKela.HoverTip()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        NinjaAudio.PlaySfx(NinjaAudioPaths.NuclearDragon);
        await CommonActions.ApplySelf<NuclearDragonPower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<NuclearDragonPower>().UpgradeValueBy(1);
    }

    public override string CustomPortraitPath => $"NuclearDragon_p.png".BigCardImagePath();
    public override string PortraitPath => $"NuclearDragon.png".CardImagePath();
    public override string BetaPortraitPath => $"beta/NuclearDragon.png".CardImagePath();
}
