using LexNinja2.LexNinja2Code.Cards.Uncommons;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Scaffolding.Content.Patches;

namespace LexNinja2.LexNinja2Code.Powers;

public class TrueLeechFriendPower : TemporaryStrengthPower, IModPowerAssetOverrides
{
    public override AbstractModel OriginModel => ModelDb.Card<TrueLeechFriend>();
    protected override bool IsPositive => false;

#pragma warning disable RITSU013
    public PowerAssetProfile AssetProfile =>
        new(
            "res://images/powers/dark_shackles_power.png",
            "res://images/powers/dark_shackles_power.png"
        );
    public string? CustomIconPath => "res://images/powers/dark_shackles_power.png";
    public string? CustomBigIconPath => "res://images/powers/dark_shackles_power.png";
#pragma warning restore RITSU013
}
