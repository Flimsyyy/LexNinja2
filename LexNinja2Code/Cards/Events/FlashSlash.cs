using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Cards;
using LexNinja2.LexNinja2Code.Api.Extensions;
using LexNinja2.LexNinja2Code.Character;
using LexNinja2.LexNinja2Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace LexNinja2.LexNinja2Code.Cards.Events;

[RegisterCard(typeof(EventCardPool))]
[RegisterTrashHeapCard]
public class FlashSlash()
    : LexNinja2BaseCard(0, CardType.Attack, CardRarity.Event, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move)];
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Exhaust, CardKeyword.Innate, NinjaKeyword.Blade];
    public override CardPoolModel VisualCardPool => ModelDb.CardPool<LexNinja2CardPool>();
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<FlashSlashPower>(), HoverTipFactory.FromPower<StrengthPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        NinjaAudio.PlaySfx(NinjaAudioPaths.FlashSlash);
        var damageResult = await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);
        var target = cardPlay.Target;
        if (target == null)
        {
            return;
        }
        var damage = damageResult.Results.SelectMany(l => l.Select(r => r.TotalDamage)).Sum();
        await PowerCmd.Apply<FlashSlashPower>(choiceContext, target, damage, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }

    public override string CustomPortraitPath => "FlashSlash_p.png".BigCardImagePath();
    public override string PortraitPath => "FlashSlash.png".CardImagePath();
}
