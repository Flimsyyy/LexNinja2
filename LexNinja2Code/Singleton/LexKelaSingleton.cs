using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LexNinja2.LexNinja2Code.Api;
using LexNinja2.LexNinja2Code.Api.Interface;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Rooms;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Models;

namespace LexNinja2.LexNinja2Code.Singleton;

[RegisterSingleton]
public class LexKelaSingleton()
    : HookedSingletonModel(HookType.Combat),
        ISecondaryResourceHookListener
{
    private static readonly Dictionary<Player, bool> _isActive = new();
    private static readonly Dictionary<Player, bool> _usedLexKela = new();

    public static void Activate(Player player)
    {
        _isActive[player] = true;
    }

    public static bool IsActive(Player player)
    {
        return _isActive.TryGetValue(player, out var active) && active;
    }

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        _usedLexKela[player] = false;
        if (!_isActive.ContainsKey(player))
            _isActive[player] = player.Character is ILexKelaPlayer;
        return Task.CompletedTask;
    }

    public Task AfterSecondaryResourceChanged(SecondaryResourceChangeContext context)
    {
        if (context.Definition.Id != LexKela.Id)
        {
            return Task.CompletedTask;
        }
        var player = context.Player;
        _isActive[player] = true;
        if (context.Delta < 0)
        {
            _usedLexKela[player] = true;
        }
        return Task.CompletedTask;
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants
    )
    {
        if (side != CombatSide.Player)
        {
            return;
        }

        if (CurrentCombatState == null)
        {
            return;
        }
        foreach (var player in CurrentCombatState.Players)
        {
            if (player.Creature.IsDead)
            {
                continue;
            }

            if (_usedLexKela[player])
            {
                _usedLexKela[player] = false;
                continue;
            }

            if (_isActive[player])
            {
                await LexKela.Gain(player, 1, this);
            }
        }
    }

    public override Task AfterCombatVictory(CombatRoom room)
    {
        foreach (var player in _isActive.Keys.ToList())
        {
            _isActive[player] = player.Character is ILexKelaPlayer;
        }
        return Task.CompletedTask;
    }
}
