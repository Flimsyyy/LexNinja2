using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Extensions;
using LexNinja2.LexNinja2Code.Api.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace LexNinja2.LexNinja2Code.Relics;

public class Sarira : LexNinja2Relic
{
    public override RelicRarity Rarity => RelicRarity.Event;

    private bool _wasUsed;
    public override bool IsUsedUp => _wasUsed;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(100)];

    public override string PackedIconPath => "Sarira.png".RelicImagePath();
    protected override string PackedIconOutlinePath => "/outline/Sarira.png".RelicImagePath();
    protected override string BigIconPath => "Sarira.png".BigRelicImagePath();

    // BaseLib requires it to be public so that it can be scanned
    [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [SavedProperty]
    public bool WasUsed
    {
        get => this._wasUsed;
        set
        {
            AssertMutable();
            _wasUsed = value;
            if (!IsUsedUp)
                return;
            Status = RelicStatus.Disabled;
        }
    }

    public override bool ShouldDieLate(Creature creature)
    {
        return creature != Owner.Creature || WasUsed;
    }

    public override async Task AfterPreventingDeath(Creature creature)
    {
        Flash();
        WasUsed = true;
        NinjaAudio.PlaySfx("res://LexNinja2/audio/SariraRevive.mp3");
        await CreatureCmd.Heal(
            creature,
            Math.Max(1M, creature.MaxHp * (DynamicVars.Heal.BaseValue / 100M))
        );
        const int lexGold = 22000000;
        SfxCmd.Play("event:/sfx/ui/gold/gold_1");
        var entry = Owner.RunState.CurrentMapPointHistoryEntry?.GetEntry(Owner.NetId);
        if (entry != null)
        {
            entry.GoldLost += lexGold;
        }
        Owner.Gold -= lexGold;
    }
}
