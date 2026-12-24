using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MiniParty.Minigames.Oiia
{
    public sealed partial class OiiaMinigameModule
    {
        struct InputStackLive
        {
            public Image Image;
            public float Y;
        }

        struct InputStackColumn
        {
            public Image[] Images;
            public Vector2[] Homes;
            public List<InputStackLive> Active;
            public Queue<Sprite> Pending;
        }

        InputStackColumn[] _inputStackLeft;
        InputStackColumn[] _inputStackRight;
        float[] _inputStackEffectLeftElapsed;
        float[] _inputStackEffectRightElapsed;
        bool[] _inputStackEffectLeftPlaying;
        bool[] _inputStackEffectRightPlaying;

        void ResetInputStacks(int slotIndex)
        {
            EnsureInputStackSlot(slotIndex);
            ResetInputStackColumn(ref _inputStackLeft[slotIndex]);
            ResetInputStackColumn(ref _inputStackRight[slotIndex]);
            ResetInputStackEffects(slotIndex);
        }

        void TickInputStacks(int slotIndex)
        {
            if (_inputStackLeft != null)
            {
                TickInputStackColumn(ref _inputStackLeft[slotIndex]);
                TickInputStackColumn(ref _inputStackRight[slotIndex]);
            }

            TickInputStackEffects(slotIndex);
        }

        /// <summary>연타로 인정된 8키. 십자키는 왼쪽, ABXY는 오른쪽. 스프라이트가 없으면 넣지 않는다.</summary>
        void PushInputStack(int slotIndex, OiiaDjPadButtonId buttonId)
        {
            if (slotIndex < 0 || slotIndex >= SlotCount)
                return;

            if (!TryGetInputStackSprite(buttonId, out Sprite sprite))
                return;

            EnsureInputStackSlot(slotIndex);
            if (IsDpadButton(buttonId))
            {
                PushInputStackColumn(ref _inputStackLeft[slotIndex], sprite);
                PlayInputStackEffect(slotIndex, left: true);
            }
            else if (IsFaceButton(buttonId))
            {
                PushInputStackColumn(ref _inputStackRight[slotIndex], sprite);
                PlayInputStackEffect(slotIndex, left: false);
            }
        }

        void EnsureInputStackSlot(int slotIndex)
        {
            if (_inputStackLeft == null)
            {
                _inputStackLeft = new InputStackColumn[SlotCount];
                _inputStackRight = new InputStackColumn[SlotCount];
            }

            if (_inputStackLeft[slotIndex].Images != null || _inputStackRight[slotIndex].Images != null)
                return;

            if (!TryGetBinding(slotIndex, out SlotUiBindings b))
                return;

            _inputStackLeft[slotIndex] = CaptureInputStackColumn(b.InputStackLeft);
            _inputStackRight[slotIndex] = CaptureInputStackColumn(b.InputStackRight);
        }

        static InputStackColumn CaptureInputStackColumn(Image[] images)
        {
            var column = new InputStackColumn();
            if (images == null || images.Length == 0)
                return column;

            column.Images = images;
            column.Homes = new Vector2[images.Length];
            column.Active = new List<InputStackLive>(images.Length);
            column.Pending = new Queue<Sprite>();
            for (var i = 0; i < images.Length; i++)
            {
                if (images[i] == null)
                    continue;

                column.Homes[i] = images[i].rectTransform.anchoredPosition;
            }

            return column;
        }

        static void ResetInputStackColumn(ref InputStackColumn column)
        {
            column.Active?.Clear();
            column.Pending?.Clear();

            Image[] images = column.Images;
            if (images == null)
                return;

            for (var i = 0; i < images.Length; i++)
            {
                Image image = images[i];
                if (image == null)
                    continue;

                image.sprite = null;
                if (column.Homes != null && i < column.Homes.Length)
                    image.rectTransform.anchoredPosition = column.Homes[i];
                image.gameObject.SetActive(false);
            }
        }

        void PushInputStackColumn(ref InputStackColumn column, Sprite sprite)
        {
            if (column.Images == null || column.Images.Length == 0 || sprite == null)
                return;

            if (column.Pending == null)
                column.Pending = new Queue<Sprite>();

            column.Pending.Enqueue(sprite);
            TrySpawnPendingInputStack(ref column);
        }

        void TickInputStackColumn(ref InputStackColumn column)
        {
            if (column.Active == null)
                return;

            float speed = Mathf.Max(0f, inputStackRiseSpeed);
            float despawnY = InputStackDespawnY(column);
            float dt = Time.deltaTime;

            for (int i = column.Active.Count - 1; i >= 0; i--)
            {
                InputStackLive live = column.Active[i];
                live.Y += speed * dt;
                if (live.Y > despawnY)
                {
                    RecycleInputStackImage(live.Image);
                    column.Active.RemoveAt(i);
                    continue;
                }

                column.Active[i] = live;
                ApplyInputStackLivePosition(column, live);
            }

            TrySpawnPendingInputStack(ref column);
        }

        void TrySpawnPendingInputStack(ref InputStackColumn column)
        {
            if (column.Pending == null || column.Pending.Count == 0)
                return;

            if (column.Active == null)
                column.Active = new List<InputStackLive>(column.Images != null ? column.Images.Length : 0);

            if (!CanSpawnInputStack(column))
                return;

            Image image = FindFreeInputStackImage(column);
            if (image == null)
                return;

            Sprite sprite = column.Pending.Dequeue();
            float spawnY = InputStackSpawnY(column);
            image.sprite = sprite;
            image.gameObject.SetActive(true);

            var live = new InputStackLive
            {
                Image = image,
                Y = spawnY
            };
            column.Active.Add(live);
            ApplyInputStackLivePosition(column, live);
        }

        static bool CanSpawnInputStack(InputStackColumn column)
        {
            if (column.Active == null || column.Active.Count == 0)
                return true;

            float lowestY = column.Active[0].Y;
            for (var i = 1; i < column.Active.Count; i++)
            {
                if (column.Active[i].Y < lowestY)
                    lowestY = column.Active[i].Y;
            }

            return lowestY >= InputStackSpawnY(column) + InputStackSpacingY(column);
        }

        static Image FindFreeInputStackImage(InputStackColumn column)
        {
            Image[] images = column.Images;
            if (images == null)
                return null;

            for (var i = 0; i < images.Length; i++)
            {
                Image image = images[i];
                if (image == null)
                    continue;

                if (!image.gameObject.activeSelf)
                    return image;
            }

            return null;
        }

        static void RecycleInputStackImage(Image image)
        {
            if (image == null)
                return;

            image.sprite = null;
            image.gameObject.SetActive(false);
        }

        static void ApplyInputStackLivePosition(InputStackColumn column, InputStackLive live)
        {
            if (live.Image == null)
                return;

            float x = 0f;
            if (column.Homes != null && column.Homes.Length > 0)
                x = column.Homes[0].x;

            live.Image.rectTransform.anchoredPosition = new Vector2(x, live.Y);
        }

        static float InputStackSpawnY(InputStackColumn column)
        {
            if (column.Homes == null || column.Homes.Length == 0)
                return 0f;

            return column.Homes[0].y;
        }

        static float InputStackDespawnY(InputStackColumn column)
        {
            if (column.Homes == null || column.Homes.Length == 0)
                return 0f;

            return column.Homes[column.Homes.Length - 1].y;
        }

        static float InputStackSpacingY(InputStackColumn column)
        {
            if (column.Homes == null || column.Homes.Length < 2)
                return 0f;

            return column.Homes[1].y - column.Homes[0].y;
        }

        void EnsureInputStackEffectState()
        {
            if (_inputStackEffectLeftElapsed != null)
                return;

            _inputStackEffectLeftElapsed = new float[SlotCount];
            _inputStackEffectRightElapsed = new float[SlotCount];
            _inputStackEffectLeftPlaying = new bool[SlotCount];
            _inputStackEffectRightPlaying = new bool[SlotCount];
        }

        void ResetInputStackEffects(int slotIndex)
        {
            EnsureInputStackEffectState();
            _inputStackEffectLeftElapsed[slotIndex] = 0f;
            _inputStackEffectRightElapsed[slotIndex] = 0f;
            _inputStackEffectLeftPlaying[slotIndex] = false;
            _inputStackEffectRightPlaying[slotIndex] = false;

            if (!TryGetBinding(slotIndex, out SlotUiBindings b))
                return;

            HideInputStackEffect(b.InputStackEffectLeft);
            HideInputStackEffect(b.InputStackEffectRight);
        }

        void PlayInputStackEffect(int slotIndex, bool left)
        {
            EnsureInputStackEffectState();
            if (!TryGetBinding(slotIndex, out SlotUiBindings b))
                return;

            Image effect = left ? b.InputStackEffectLeft : b.InputStackEffectRight;
            if (effect == null)
                return;

            if (left)
            {
                _inputStackEffectLeftElapsed[slotIndex] = 0f;
                _inputStackEffectLeftPlaying[slotIndex] = true;
            }
            else
            {
                _inputStackEffectRightElapsed[slotIndex] = 0f;
                _inputStackEffectRightPlaying[slotIndex] = true;
            }

            effect.gameObject.SetActive(true);
            SetInputStackEffectAlpha(effect, 1f);

            if (inputStackEffectFadeSeconds <= 0f)
            {
                HideInputStackEffect(effect);
                if (left)
                    _inputStackEffectLeftPlaying[slotIndex] = false;
                else
                    _inputStackEffectRightPlaying[slotIndex] = false;
            }
        }

        void TickInputStackEffects(int slotIndex)
        {
            EnsureInputStackEffectState();
            if (!TryGetBinding(slotIndex, out SlotUiBindings b))
                return;

            TickInputStackEffect(
                b.InputStackEffectLeft,
                ref _inputStackEffectLeftElapsed[slotIndex],
                ref _inputStackEffectLeftPlaying[slotIndex]);
            TickInputStackEffect(
                b.InputStackEffectRight,
                ref _inputStackEffectRightElapsed[slotIndex],
                ref _inputStackEffectRightPlaying[slotIndex]);
        }

        void TickInputStackEffect(Image effect, ref float elapsed, ref bool playing)
        {
            if (!playing)
                return;

            if (effect == null)
            {
                playing = false;
                return;
            }

            float duration = inputStackEffectFadeSeconds;
            elapsed += Time.deltaTime;
            if (duration <= 0f || elapsed >= duration)
            {
                HideInputStackEffect(effect);
                playing = false;
                elapsed = 0f;
                return;
            }

            SetInputStackEffectAlpha(effect, 1f - elapsed / duration);
        }

        static void HideInputStackEffect(Image effect)
        {
            if (effect == null)
                return;

            SetInputStackEffectAlpha(effect, 0f);
            effect.gameObject.SetActive(false);
        }

        static void SetInputStackEffectAlpha(Image effect, float alpha)
        {
            Color color = effect.color;
            color.a = Mathf.Clamp01(alpha);
            effect.color = color;
        }

        bool TryGetInputStackSprite(OiiaDjPadButtonId id, out Sprite sprite)
        {
            sprite = id switch
            {
                OiiaDjPadButtonId.Up => inputStackUp,
                OiiaDjPadButtonId.Down => inputStackDown,
                OiiaDjPadButtonId.Left => inputStackLeft,
                OiiaDjPadButtonId.Right => inputStackRight,
                OiiaDjPadButtonId.A => inputStackA,
                OiiaDjPadButtonId.B => inputStackB,
                OiiaDjPadButtonId.X => inputStackX,
                OiiaDjPadButtonId.Y => inputStackY,
                _ => null
            };

            return sprite != null;
        }
    }
}
