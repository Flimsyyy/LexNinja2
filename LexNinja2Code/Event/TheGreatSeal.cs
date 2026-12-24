using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Cards.Ancients;
using MegaCrit.Sts2.Core.Audio.Debug;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace LexNinja2.LexNinja2Code.Event;

[RegisterActEvent(typeof(Glory))]
public class TheGreatSeal : ModEventTemplate
{
    public override string? CustomInitialPortraitPath =>
        "res://LexNinja2/images/events/TheGreatSeal.png";
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(15, ValueProp.Unblockable | ValueProp.Unpowered)];

    // public override bool IsAllowed(IRunState runState)
    // {
    //     if (runState.Act!=ModelDb.Act<Glory>())
    //     {
    //         return false;
    //     }
    //     foreach (Player player in (IEnumerable<Player>) runState.Players)
    //     {
    //         if ((Decimal) player.Creature.CurrentHp <= this.DynamicVars.Damage.BaseValue)
    //             return false;
    //     }
    //     // if (runState.Players.Count == 1)
    //     //     return true;
    //     return true;
    // }

    protected override Task BeforeEventStarted(bool isPreFinished)
    {
        // NinjaAudio.Stop(NinjaAudioPaths.TheGreatSeal,10f);
        NinjaAudio.PlaySfx(NinjaAudioPaths.TheGreatSeal0);
        Cmd.Wait(2f, true);
        NinjaAudio.PlaySfx(NinjaAudioPaths.Hamood, 0.25f);
        // NinjaAudio.PlayLooped(NinjaAudioPaths.TheGreatSeal,0.25f);
        NinjaAudio.PlayMusicLooped(NinjaAudioPaths.TheGreatSeal2, 0.25f);
        return Task.CompletedTask;
    }

    protected override void OnEventFinished()
    {
        // NinjaAudio.Stop(NinjaAudioPaths.TheGreatSeal,15f);
        NinjaAudio.StopMusic(NinjaAudioPaths.TheGreatSeal2, 15f);
    }

    protected override IReadOnlyList<EventOption> GenerateInitialOptions() =>
        [
            new(
                this,
                SaveHamood,
                InitialOptionKey("SAVE_HAMOOD"),
                HoverTipFactory.FromCardWithCardHoverTips<Normality>()
            ),
            new(this, KillHamood, InitialOptionKey("KILL_HAMOOD")),
            new(
                this,
                HamoodKillAll,
                InitialOptionKey("HAMOOD_KILL_ALL"),
                HoverTipFactory.FromCardWithCardHoverTips<HamoodKillAll>()
            ),
        ];

    private async Task SaveHamood()
    {
        CardCmd.PreviewCardPileAdd(
            await CardPileCmd.Add(Owner!.RunState.CreateCard<Normality>(Owner), PileType.Deck)
        );
        for (var i = 0; i < 2; i++)
        {
            await RelicCmd.Obtain(
                RelicFactory.PullNextRelicFromFront(Owner, RelicRarity.Rare).ToMutable(),
                Owner
            );
        }
        SetEventFinished(PageDescription("OPTION_1"));
    }

    private async Task KillHamood()
    {
        await CreatureCmd.Damage(
            new ThrowingPlayerChoiceContext(),
            Owner!.Creature,
            DynamicVars.Damage,
            null,
            null
        );
        await CardPileCmd.RemoveFromDeck(
            (
                await CardSelectCmd.FromDeckForRemoval(
                    base.Owner,
                    new CardSelectorPrefs(CardSelectorPrefs.RemoveSelectionPrompt, 2)
                )
            ).ToList()
        );
        SetEventFinished(PageDescription("OPTION_2"));
        NinjaAudio.PlaySfx(NinjaAudioPaths.KillYourGrandpa);
        await Cmd.Wait(2.5f);
        NinjaAudio.PlaySfx(NinjaAudioPaths.HamoodKick);
        NDebugAudioManager.Instance?.Play("blunt_attack.mp3", 0.8f, PitchVariance.Medium);
        await Cmd.Wait(1.5f);
        NDebugAudioManager.Instance?.Play("heavy_attack.mp3", 0.8f, PitchVariance.Medium);
        NinjaAudio.PlaySfx(NinjaAudioPaths.KillHamood);
    }

    private async Task HamoodKillAll()
    {
        NinjaAudio.PlaySfx(NinjaAudioPaths.Hamood);
        NinjaAudio.PlaySfx(NinjaAudioPaths.KillAll);
        CardCmd.PreviewCardPileAdd(
            await CardPileCmd.Add(Owner!.RunState.CreateCard<HamoodKillAll>(Owner), PileType.Deck)
        );
        SetEventFinished(PageDescription("OPTION_3"));
    }
}
