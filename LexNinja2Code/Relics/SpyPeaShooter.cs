using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Extensions;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Relics;
using LexNinja2.LexNinja2Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace LexNinja2.LexNinja2Code.Relics;

[RegisterTrashHeapRelic]
public class SpyPeaShooter : LexNinja2Relic
{
    public override RelicRarity Rarity => RelicRarity.Event;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<PeaShooter>(3)];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<PeaShooter>(3)];

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player
    )
    {
        if (player != Owner || player.PlayerCombatState is not { TurnNumber: 1 })
        {
            return;
        }
        Flash();
        NinjaAudio.PlaySfx(NinjaAudioPaths.SpyPeaShooter);
        await PowerCmd.Apply<PeaShooter>(
            choiceContext,
            Owner.Creature,
            DynamicVars.Power<PeaShooter>().BaseValue,
            Owner.Creature,
            null
        );
    }
}
