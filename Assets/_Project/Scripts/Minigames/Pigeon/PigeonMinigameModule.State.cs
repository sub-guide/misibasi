using System.Collections.Generic;
using UnityEngine;

namespace MiniParty.Minigames.Pigeon
{
    public sealed partial class PigeonMinigameModule
    {
        enum PourPhase
        {
            Cooldown,
            Forward,
            Spawning,
            Reverse
        }

        enum PeckPhase
        {
            Idle,
            Forward,
            Reverse
        }

        enum RamenKind
        {
            Shin,
            Bul
        }

        struct FloorPile
        {
            public GameObject Go;
            public Collider2D Col;
            public SpriteRenderer Sr;
            public RamenKind Kind;
        }

        MinigameContext _ctx;
        bool _running;
        readonly bool[] _participatedMask = new bool[SlotCount];

        bool _pourArmed;
        int _nextSortingOrder;

        readonly PourPhase[] _pourPhase = new PourPhase[PourCupCount];
        readonly float[] _pourElapsed = new float[PourCupCount];
        readonly float[] _pourClipDuration = new float[PourCupCount];
        readonly float[] _pourDelayWait = new float[PourCupCount];
        readonly Vector2[][] _pourJitters = new Vector2[PourCupCount][];
        readonly int[] _pourJitterCount = new int[PourCupCount];
        readonly int[] _pourJitterIndex = new int[PourCupCount];

        readonly List<FloorPile> _floorPiles = new List<FloorPile>();
        readonly PeckPhase[] _peckPhase = new PeckPhase[SlotCount];
        readonly bool[] _peckFromRight = new bool[SlotCount];
        readonly float[] _peckElapsed = new float[SlotCount];
        readonly float[] _peckClipDuration = new float[SlotCount];
        readonly int[] _score = new int[SlotCount];
        readonly bool[] _spicyStunPending = new bool[SlotCount];
        readonly int[] _spicyStunRemaining = new int[SlotCount];
        readonly Collider2D[] _peckOverlap = new Collider2D[24];

        bool _completing;
        float _roundElapsed;
        float _bufferSeconds;
        float _bufferJumpAt;
        float _randomSfxWait;
    }
}
