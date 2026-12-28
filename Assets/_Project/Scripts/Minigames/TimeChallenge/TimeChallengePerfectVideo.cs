using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace MiniParty.Minigames.TimeChallenge
{
    /// <summary>
    /// 목표 시간 적중 시 해당 플레이어 책상을 가리는 정사각형으로 영상을 재생하고,
    /// 화면 중앙으로 옮기며 키운다.
    /// </summary>
    public sealed class TimeChallengePerfectVideo : MonoBehaviour
    {
        const int OverlaySort = 80;
        const float CenterMoveSeconds = 2f;
        const float CenterScale = 5f;

        static readonly List<TimeChallengePerfectVideo> Active =
            new List<TimeChallengePerfectVideo>(4);

        VideoPlayer _player;
        AudioSource _audio;
        RenderTexture _rt;
        bool _started;
        float _stopAt = -1f;
        float _audioGain = 1f;
        Vector3 _homePos;
        Vector3 _homeScale = Vector3.one;
        Vector3 _centerPos;
        float _moveStart = -1f;

        public static void PlayOver(
            TimeChallengeLedClock clock,
            TimeChallengeTableButton table,
            VideoClip clip,
            float volume,
            float playSeconds)
        {
            if (clip == null)
                return;

            if (clock == null && table == null)
                return;

            if (!TryGetStartBounds(clock, table, out Bounds bounds))
                return;

            var go = new GameObject("PerfectHitVideo", typeof(RectTransform));
            var overlay = go.AddComponent<TimeChallengePerfectVideo>();
            overlay._stopAt = Time.unscaledTime + Mathf.Max(0.2f, playSeconds);
            overlay.Build(bounds, clip, volume);
            Active.Add(overlay);
        }

        void Update()
        {
            if (_moveStart >= 0f)
            {
                float t = Mathf.Clamp01((Time.unscaledTime - _moveStart) / CenterMoveSeconds);
                ApplyCenterMove(t);
            }

            if (_stopAt > 0f && Time.unscaledTime >= _stopAt)
                Destroy(gameObject);
        }

        public static void StopAll()
        {
            for (var i = Active.Count - 1; i >= 0; i--)
            {
                TimeChallengePerfectVideo overlay = Active[i];
                if (overlay != null)
                    Destroy(overlay.gameObject);
            }

            Active.Clear();
        }

        void OnDestroy()
        {
            Active.Remove(this);
            if (_player != null)
            {
                _player.prepareCompleted -= OnPrepared;
                _player.Stop();
                _player.targetTexture = null;
            }

            if (_rt != null)
            {
                _rt.Release();
                Destroy(_rt);
                _rt = null;
            }
        }

        void Build(Bounds bounds, VideoClip clip, float volume)
        {
            var root = (RectTransform)transform;
            root.anchorMin = new Vector2(0.5f, 0.5f);
            root.anchorMax = new Vector2(0.5f, 0.5f);
            root.pivot = new Vector2(0.5f, 0.5f);
            float side = Mathf.Max(8f, Mathf.Max(bounds.size.x, bounds.size.y));
            root.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, side);
            root.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, side);
            root.localScale = Vector3.one;
            root.position = new Vector3(bounds.center.x, bounds.center.y, 0f);

            _homePos = root.position;
            _homeScale = root.localScale;
            _centerPos = ScreenCenter();

            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = Camera.main;
            canvas.sortingOrder = OverlaySort;
            gameObject.AddComponent<RectMask2D>();

            var imageGo = new GameObject("Video", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
            imageGo.transform.SetParent(transform, false);
            var imageRt = imageGo.GetComponent<RectTransform>();
            imageRt.anchorMin = Vector2.zero;
            imageRt.anchorMax = Vector2.one;
            imageRt.offsetMin = Vector2.zero;
            imageRt.offsetMax = Vector2.zero;

            var image = imageGo.GetComponent<RawImage>();
            image.color = Color.white;
            image.raycastTarget = false;

            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _audio.loop = true;
            _audio.spatialBlend = 0f;
            _audioGain = Mathf.Max(0.01f, volume);
            _audio.volume = Mathf.Clamp01(_audioGain);

            _player = gameObject.AddComponent<VideoPlayer>();
            _player.playOnAwake = false;
            _player.isLooping = true;
            _player.skipOnDrop = true;
            _player.waitForFirstFrame = true;
            _player.renderMode = VideoRenderMode.RenderTexture;
            _player.audioOutputMode = VideoAudioOutputMode.AudioSource;
            _player.prepareCompleted += OnPrepared;

            _player.source = VideoSource.VideoClip;
            _player.clip = clip;

            _rt = new RenderTexture(720, 720, 0, RenderTextureFormat.ARGB32)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            _rt.Create();
            _player.targetTexture = _rt;
            image.texture = _rt;

            _player.controlledAudioTrackCount = 1;
            _player.EnableAudioTrack(0, true);
            _player.SetTargetAudioSource(0, _audio);
            _player.SetDirectAudioVolume(0, 1f);
            _player.Prepare();
        }

        void ApplyCenterMove(float t)
        {
            transform.position = Vector3.Lerp(_homePos, _centerPos, t);
            transform.localScale = _homeScale * Mathf.Lerp(1f, CenterScale, t);
        }

        static Vector3 ScreenCenter()
        {
            Camera cam = Camera.main;
            if (cam != null)
                return new Vector3(cam.transform.position.x, cam.transform.position.y, 0f);

            return new Vector3(960f, 540f, 0f);
        }

        void OnAudioFilterRead(float[] data, int channels)
        {
            float gain = _audioGain;
            if (gain <= 1.01f || data == null)
                return;

            for (var i = 0; i < data.Length; i++)
                data[i] = Mathf.Clamp(data[i] * gain, -1f, 1f);
        }

        void OnPrepared(VideoPlayer source)
        {
            if (source == null || _started)
                return;

            _started = true;
            source.Play();
            if (_audio != null && !_audio.isPlaying)
                _audio.Play();

            _moveStart = Time.unscaledTime;
            ApplyCenterMove(0f);
        }

        static bool TryGetStartBounds(TimeChallengeLedClock clock, TimeChallengeTableButton table, out Bounds bounds)
        {
            bounds = new Bounds();
            if (TryGetSpriteBounds(table != null ? table.transform : null, out bounds))
                return true;

            return TryGetSpriteBounds(clock != null ? clock.transform : null, out bounds);
        }

        static bool TryGetSpriteBounds(Transform root, out Bounds bounds)
        {
            bounds = new Bounds();
            if (root == null)
                return false;

            SpriteRenderer self = root.GetComponent<SpriteRenderer>();
            if (self != null && self.sprite != null)
            {
                bounds = self.bounds;
                return true;
            }

            SpriteRenderer[] renderers = root.GetComponentsInChildren<SpriteRenderer>(true);
            var any = false;
            for (var i = 0; i < renderers.Length; i++)
            {
                SpriteRenderer sr = renderers[i];
                if (sr == null || sr.sprite == null)
                    continue;

                if (!any)
                {
                    bounds = sr.bounds;
                    any = true;
                }
                else
                {
                    bounds.Encapsulate(sr.bounds);
                }
            }

            return any;
        }
    }
}
