using LexNinja2.LexNinja2Code.Cards.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LexNinja2.LexNinja2Code.Powers;

public class FlashSlashPower : TemporaryStrengthPower
{
    public override AbstractModel OriginModel => ModelDb.Card<FlashSlash>();
    protected override bool IsPositive => false;
}
