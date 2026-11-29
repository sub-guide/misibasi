using UnityEngine;
using UnityEngine.UI;

namespace MiniParty.Minigames.Oiia
{
    public sealed partial class OiiaMinigameModule
    {
        struct InputStackColumn
        {
            public Image[] Images;
            public Vector2[] Homes;
            public int Count;
            public Vector2 Offset;
            public Vector2 FromOffset;
            public float Elapsed;
            public bool Rising;
        }

        InputStackColumn[] _inputStackLeft;
        InputStackColumn[] _inputStackRight;

        void ResetInputStacks(int slotIndex)
        {
            EnsureInputStackSlot(slotIndex);
            ResetInputStackColumn(ref _inputStackLeft[slotIndex]);
            ResetInputStackColumn(ref _inputStackRight[slotIndex]);
        }

        void TickInputStacks(int slotIndex)
        {
            if (_inputStackLeft == null)
                return;

            TickInputStackColumn(ref _inputStackLeft[slotIndex]);
            TickInputStackColumn(ref _inputStackRight[slotIndex]);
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
                PushInputStackColumn(ref _inputStackLeft[slotIndex], sprite);
            else if (IsFaceButton(buttonId))
                PushInputStackColumn(ref _inputStackRight[slotIndex], sprite);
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
            column.Count = 0;
            column.Offset = Vector2.zero;
            column.FromOffset = Vector2.zero;
            column.Elapsed = 0f;
            column.Rising = false;

            Image[] images = column.Images;
            if (images == null)
                return;

            for (var i = 0; i < images.Length; i++)
            {
                Image image = images[i];
                if (image == null)
                    continue;

                image.sprite = null;
                image.rectTransform.anchoredPosition = column.Homes[i];
                image.gameObject.SetActive(false);
            }
        }

        void PushInputStackColumn(ref InputStackColumn column, Sprite sprite)
        {
            Image[] images = column.Images;
            if (images == null || images.Length == 0 || sprite == null)
                return;

            int capacity = images.Length;
            Vector2 step = InputStackStep(column);
            column.FromOffset = -step + column.Offset;
            column.Elapsed = 0f;
            column.Rising = inputStackRiseSeconds > 0f;
            column.Offset = column.Rising ? column.FromOffset : Vector2.zero;

            int visible = Mathf.Min(column.Count + 1, capacity);
            for (var i = visible - 1; i >= 1; i--)
            {
                Image destination = images[i];
                Image source = images[i - 1];
                if (destination == null)
                    continue;

                destination.sprite = source != null ? source.sprite : null;
                destination.gameObject.SetActive(destination.sprite != null);
            }

            if (images[0] != null)
            {
                images[0].sprite = sprite;
                images[0].gameObject.SetActive(true);
            }

            for (var i = visible; i < capacity; i++)
            {
                Image image = images[i];
                if (image == null)
                    continue;

                image.sprite = null;
                image.gameObject.SetActive(false);
            }

            column.Count = visible;
            ApplyInputStackPositions(ref column);
        }

        void TickInputStackColumn(ref InputStackColumn column)
        {
            if (!column.Rising)
                return;

            column.Elapsed += Time.deltaTime;
            float duration = inputStackRiseSeconds;
            float t = duration <= 0f ? 1f : Mathf.Clamp01(column.Elapsed / duration);
            column.Offset = Vector2.Lerp(column.FromOffset, Vector2.zero, t);
            ApplyInputStackPositions(ref column);
            if (t >= 1f)
                column.Rising = false;
        }

        static void ApplyInputStackPositions(ref InputStackColumn column)
        {
            Image[] images = column.Images;
            if (images == null)
                return;

            int visible = Mathf.Min(column.Count, images.Length);
            for (var i = 0; i < visible; i++)
            {
                Image image = images[i];
                if (image == null || !image.gameObject.activeSelf)
                    continue;

                image.rectTransform.anchoredPosition = column.Homes[i] + column.Offset;
            }
        }

        static Vector2 InputStackStep(InputStackColumn column)
        {
            if (column.Homes == null || column.Homes.Length < 2)
                return Vector2.zero;

            return column.Homes[1] - column.Homes[0];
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
