using UnityEngine;

namespace MiniParty.Minigames.Oiia
{
    public sealed partial class OiiaMinigameModule
    {
        public const int SlotCount = 4;

        /// <summary>디제잉 레이브 SNES 10키 수. <see cref="OiiaDjPadButtonId"/> 와 동일.</summary>
        public const int DjPadButtonCount = 10;

        /// <summary>SubPatternGuide 고정 문구. 표시는 대문자 접두만.</summary>
        const string SubPatternLower = "oiiaiooiiiai";

        /// <summary>L/R 보너스 게이지 최대치.</summary>
        const float LrGaugeMax = 100f;

        const float MainRoundMinSeconds = 1f;
    }
}
