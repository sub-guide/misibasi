using System.Collections;
using UnityEngine;

namespace MiniParty.Minigames.Flounder
{
    public sealed partial class FlounderGameManager
    {
        [Header("후원·라운드 음원 (순서 재생)")]
        [Tooltip("전체 후원창 — 3초 intro")]
        [SerializeField] AudioClip startDonationIntroClip;
        [Tooltip("intro 종료 후 TTS")]
        [SerializeField] AudioClip startDonationTtsClip;
        [Tooltip("카운트다운 시작 시 재생 (5초 카운트 + 25초 플레이)")]
        [SerializeField] AudioClip countdownBgmClip;
        [SerializeField] AudioSource startDonationBgmSource;
        [Tooltip("TTS(광어_tts) 볼륨")]
        [SerializeField] [Range(0f, 1f)] float startDonationBgmVolume = 1f;
        [Tooltip("시작 intro·카운트다운 노래 볼륨")]
        [SerializeField] [Range(0f, 1f)] float startDonationSongVolume = 0.5f;
        [Tooltip("1,000·3,000·5,000원 후원")]
        [SerializeField] AudioClip smallDonationClip;
        [Tooltip("10,000·30,000·50,000원 후원")]
        [SerializeField] AudioClip midDonationClip;
        [Tooltip("1,000,000원 후원")]
        [SerializeField] AudioClip millionDonationClip;
        [SerializeField] AudioSource donationSfxSource;
        [Tooltip("0=1P … 3=4P. 같은 슬롯 후원음은 이 소스에서 바로 끊고 새 소리를 낸다.")]
        [SerializeField] AudioSource[] slotDonationSfxSources;
        [Tooltip("1,000·3,000·5,000원 후원음")]
        [SerializeField] [Range(0f, 1f)] float donationSfxVolume = 0.7f;
        [Tooltip("10,000·30,000·50,000원 후원음")]
        [SerializeField] [Range(0f, 1f)] float midDonationSfxVolume = 1f;
        [SerializeField] [Range(0f, 1f)] float millionDonationVolume = 1f;

        Coroutine _startDonationBgmRoutine;
        bool _bgmPausedForMillion;
        bool _millionAudioHold;
        float _millionAudioRemaining;

        public void PlayCountdownBgm()
        {
            if (startDonationBgmSource == null || countdownBgmClip == null)
            {
                Debug.LogWarning("[FlounderGameManager] startDonationBgmSource / countdownBgmClip 을 Inspector에 연결하세요.", this);
                return;
            }

            PrepareClip(countdownBgmClip);
            startDonationBgmSource.volume = startDonationSongVolume;
            startDonationBgmSource.loop = false;
            startDonationBgmSource.clip = countdownBgmClip;
            startDonationBgmSource.time = 0f;
            startDonationBgmSource.Stop();
            startDonationBgmSource.Play();

            if (!startDonationBgmSource.isPlaying)
                startDonationBgmSource.PlayOneShot(countdownBgmClip, startDonationSongVolume);
        }

        public void PlayStartDonationBgm()
        {
            if (_startDonationBgmRoutine != null)
                StopCoroutine(_startDonationBgmRoutine);

            _startDonationBgmRoutine = StartCoroutine(PlayStartDonationSequenceRoutine());
        }

        IEnumerator PlayStartDonationSequenceRoutine()
        {
            if (startDonationBgmSource == null || startDonationIntroClip == null)
            {
                Debug.LogWarning("[FlounderGameManager] startDonationBgmSource / startDonationIntroClip 을 Inspector에 연결하세요.", this);
                _startDonationBgmRoutine = null;
                yield break;
            }

            yield return PlayClipToEnd(startDonationBgmSource, startDonationIntroClip, startDonationSongVolume);

            if (startDonationTtsClip != null)
                yield return PlayClipToEnd(startDonationBgmSource, startDonationTtsClip, startDonationBgmVolume);

            _startDonationBgmRoutine = null;
        }

        static void PrepareClip(AudioClip clip)
        {
            if (clip.loadState == AudioDataLoadState.Unloaded)
                clip.LoadAudioData();
        }

        static IEnumerator PlayClipToEnd(AudioSource source, AudioClip clip, float volume)
        {
            PrepareClip(clip);
            yield return null;

            source.volume = volume;
            source.loop = false;
            source.clip = clip;
            source.time = 0f;
            source.Stop();
            source.Play();

            if (!source.isPlaying)
            {
                source.PlayOneShot(clip, volume);
                yield return new WaitForSeconds(clip.length);
                yield break;
            }

            float safety = clip.length + 0.25f;
            float elapsed = 0f;
            while (source.isPlaying && elapsed < safety)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        public void StopStartDonationBgm()
        {
            if (_startDonationBgmRoutine != null)
            {
                StopCoroutine(_startDonationBgmRoutine);
                _startDonationBgmRoutine = null;
            }

            StopMillionDonationAudio(resumeBgm: false);
            StopAllSlotDonationSfx();

            if (startDonationBgmSource != null && (startDonationBgmSource.isPlaying || _bgmPausedForMillion))
                startDonationBgmSource.Stop();

            _bgmPausedForMillion = false;
        }

        public bool IsMillionCountdownHeld => _millionAudioHold;

        public float MillionDonationClipSeconds =>
            millionDonationClip != null ? millionDonationClip.length : 0f;

        public void PlayGameplayDonationSfx(int slotIndex, int amountWon)
        {
            if (_millionAudioHold)
                return;

            AudioClip clip = ResolveGameplayDonationSfx(amountWon);
            AudioSource source = GetSlotDonationSfxSource(slotIndex);
            if (clip == null || source == null)
            {
                if (clip == null && amountWon != FlounderDonationUiConstants.MillionAmountWon)
                    Debug.LogWarning("[FlounderGameManager] smallDonationClip / midDonationClip 을 Inspector에 연결하세요.", this);
                else if (source == null)
                    Debug.LogWarning("[FlounderGameManager] slotDonationSfxSources 를 Inspector에 연결하세요.", this);
                return;
            }

            PrepareClip(clip);
            source.Stop();
            source.clip = clip;
            source.volume = ResolveGameplayDonationSfxVolume(amountWon);
            source.loop = false;
            source.time = 0f;
            source.Play();
        }

        public void BeginMillionDonationAudio()
        {
            if (donationSfxSource == null || millionDonationClip == null)
            {
                Debug.LogWarning("[FlounderGameManager] donationSfxSource / millionDonationClip 을 Inspector에 연결하세요.", this);
                return;
            }

            if (donationSfxSource.isPlaying)
                donationSfxSource.Stop();

            StopAllSlotDonationSfx();

            if (startDonationBgmSource != null && startDonationBgmSource.isPlaying)
            {
                startDonationBgmSource.Pause();
                _bgmPausedForMillion = true;
            }

            PrepareClip(millionDonationClip);
            donationSfxSource.loop = false;
            donationSfxSource.clip = millionDonationClip;
            donationSfxSource.volume = millionDonationVolume;
            donationSfxSource.time = 0f;
            donationSfxSource.Play();

            _millionAudioHold = true;
            _millionAudioRemaining = Mathf.Max(0.01f, millionDonationClip.length);
        }

        public void TickMillionDonationAudio(float deltaTime)
        {
            if (!_millionAudioHold)
                return;

            _millionAudioRemaining -= deltaTime;
            if (_millionAudioRemaining > 0f)
                return;

            StopMillionDonationAudio(resumeBgm: true);
        }

        void StopMillionDonationAudio(bool resumeBgm)
        {
            if (donationSfxSource != null && donationSfxSource.clip == millionDonationClip)
                donationSfxSource.Stop();

            _millionAudioHold = false;
            _millionAudioRemaining = 0f;

            if (!resumeBgm || !_bgmPausedForMillion || startDonationBgmSource == null)
            {
                _bgmPausedForMillion = false;
                return;
            }

            startDonationBgmSource.UnPause();
            _bgmPausedForMillion = false;
        }

        AudioSource GetSlotDonationSfxSource(int slotIndex)
        {
            if (slotDonationSfxSources == null || slotIndex < 0 || slotIndex >= slotDonationSfxSources.Length)
                return null;

            return slotDonationSfxSources[slotIndex];
        }

        void StopAllSlotDonationSfx()
        {
            if (slotDonationSfxSources == null)
                return;

            for (var i = 0; i < slotDonationSfxSources.Length; i++)
            {
                if (slotDonationSfxSources[i] != null && slotDonationSfxSources[i].isPlaying)
                    slotDonationSfxSources[i].Stop();
            }
        }

        AudioClip ResolveGameplayDonationSfx(int amountWon)
        {
            if (amountWon == 1000 || amountWon == 3000 || amountWon == 5000)
                return smallDonationClip;
            if (amountWon == 10000 || amountWon == 30000 || amountWon == 50000)
                return midDonationClip;
            return null;
        }

        float ResolveGameplayDonationSfxVolume(int amountWon)
        {
            if (amountWon == 10000 || amountWon == 30000 || amountWon == 50000)
                return midDonationSfxVolume;
            return donationSfxVolume;
        }
    }
}
