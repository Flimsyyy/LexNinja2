using System.Threading.Tasks;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Extensions;
using LexNinja2.LexNinja2Code.Api.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace LexNinja2.LexNinja2Code.Powers;

public class SandWall : LexNinja2Power
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomIconPath => "SandWall.png".PowerImagePath();
    public override string? CustomBigIconPath => "SandWall.png".BigPowerImagePath();

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player
    )
    {
        if (player != Owner.Player)
            return;
        Flash();
        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
        if (Owner.HasPower<BuildSandWallPower>())
        {
            NinjaAudio.PlaySfx("res://LexNinja2/audio/BigSandWall.mp3");
            await PowerCmd.Apply<SandWall>(choiceContext, Owner, -1, Owner, null);
            return;
        }
        NinjaAudio.PlaySfx("res://LexNinja2/audio/SandWall.mp3");
        await PowerCmd.Apply<SandWall>(choiceContext, Owner, -(Amount / 2), Owner, null);
    }
}
