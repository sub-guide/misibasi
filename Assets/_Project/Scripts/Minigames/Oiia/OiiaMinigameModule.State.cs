using MiniParty.Core;
using MiniParty.Minigames;
using UnityEngine;

namespace MiniParty.Minigames.Oiia
{
    public sealed partial class OiiaMinigameModule
    {
        MinigameContext _ctx;

        SlotUiBindings[] bindings;

        SlotRuntime[] _slots;
        bool _running;

        float _remainingMainTime;

        float _roundElapsed;

        bool _tier2Active;

        readonly bool[] _aliveMask = new bool[SlotCount];

        AudioSource _tierBgmRuntime;
    }
}
