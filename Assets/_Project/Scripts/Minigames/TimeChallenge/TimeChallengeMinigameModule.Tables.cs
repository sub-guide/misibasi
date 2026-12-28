using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

namespace MiniParty.Minigames.TimeChallenge
{
    public sealed partial class TimeChallengeMinigameModule
    {
        [SerializeField] TimeChallengeTableButton[] playerTables = new TimeChallengeTableButton[SlotCount];

        [Header("스톱워치 효과음")]
        [SerializeField] AudioClip stopwatchClickClip;
        [SerializeField] [Range(0f, 1f)] float stopwatchClickVolume = 1f;
        [SerializeField] AudioClip difficultyUpClip;
        [SerializeField] [Range(0f, 1f)] float difficultyUpVolume = 1f;

        AudioSource _stopwatchClickSource;
        AudioSource _difficultyUpSource;

        void EnsureStopwatchClickAudio()
        {
            if (_stopwatchClickSource == null)
                _stopwatchClickSource = GetComponent<AudioSource>();
            if (_stopwatchClickSource == null)
                _stopwatchClickSource = gameObject.AddComponent<AudioSource>();

            _stopwatchClickSource.playOnAwake = false;
            _stopwatchClickSource.spatialBlend = 0f;
            _stopwatchClickSource.loop = false;
        }

        void PlayStopwatchClick()
        {
            if (stopwatchClickClip == null)
                return;

            EnsureStopwatchClickAudio();
            _stopwatchClickSource.PlayOneShot(stopwatchClickClip, Mathf.Clamp01(stopwatchClickVolume));
        }

        [Header("목표 시간 적중 영상")]
        [SerializeField] VideoClip perfectHitVideo;
        [SerializeField] float perfectHitVolume = 2.4f;
        [SerializeField] float perfectHitVideoSeconds = DefaultPerfectHitVideoSeconds;
        [SerializeField] float perfectHitRevealSeconds = DefaultPerfectHitRevealSeconds;

        [Header("실험")]
        [Tooltip("에디터 Play 한 판만. 라운드 1의 1P 기록을 목표시간 03:00으로 맞춥니다. 확인 후 끄세요.")]
        [SerializeField] bool debugForce1PRound1Perfect;

        void BindPlayerTablesFromScene()
        {
            var found = new List<TimeChallengeTableButton>(8);
            SpriteRenderer[] renderers = FindObjectsOfType<SpriteRenderer>(true);
            for (var i = 0; i < renderers.Length; i++)
            {
                SpriteRenderer sr = renderers[i];
                if (sr == null || !IsNeonTableSprite(sr.sprite))
                    continue;

                TimeChallengeTableButton table = sr.GetComponent<TimeChallengeTableButton>();
                if (table == null)
                    table = sr.gameObject.AddComponent<TimeChallengeTableButton>();

                table.CaptureRest();
                table.SetPressed(false);
                table.gameObject.SetActive(true);
                found.Add(table);
            }

            found.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
            playerTables = new TimeChallengeTableButton[SlotCount];
            int count = Mathf.Min(SlotCount, found.Count);
            for (var i = 0; i < count; i++)
                playerTables[i] = found[i];
        }

        void TickTableButtons()
        {
            for (var i = 0; i < SlotCount; i++)
            {
                TimeChallengeTableButton table = GetArray(playerTables, i);
                if (table == null)
                    continue;

                table.SetPressed(IsClockButtonHeld(i));
            }
        }

        static bool IsNeonTableSprite(Sprite sprite)
        {
            if (sprite == null)
                return false;

            string n = sprite.name;
            return n.IndexOf("테이블", System.StringComparison.Ordinal) >= 0;
        }
    }
}
