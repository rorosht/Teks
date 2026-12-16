using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TeksMaster.Visuals;

namespace TeksMaster.UI
{
    public class UiButtonHoverEffect : MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerDownHandler,
        IPointerUpHandler
    {
        public float HoverScale = 1.03f;
        public float HighlightAlpha = 0.14f;

        private Button _button;
        private Image _overlayImg;
        private Vector3 _baseScale = Vector3.one;
        private bool _baseScaleCaptured;
        private bool _hovered;
        private bool _pressed;

        private void Awake()
        {
            _button = GetComponent<Button>();
            CaptureBaseScale();
            EnsureOverlay();
        }

        private void OnDisable()
        {
            _hovered = false;
            _pressed = false;
            if (_baseScaleCaptured)
            {
                transform.localScale = _baseScale;
            }
            if (_overlayImg != null)
            {
                _overlayImg.color = new Color(1f, 1f, 1f, 0f);
            }
        }

        private void CaptureBaseScale()
        {
            if (!_baseScaleCaptured)
            {
                _baseScale = transform.localScale;
                _baseScaleCaptured = true;
            }
        }

        private void EnsureOverlay()
        {
            if (_overlayImg != null) return;

            var existing = transform.Find("HoverOverlay");
            if (existing != null)
            {
                _overlayImg = existing.GetComponent<Image>();
                return;
            }

            var go = new GameObject("HoverOverlay", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            _overlayImg = go.GetComponent<Image>();
            _overlayImg.sprite = CardArtGenerator.GetRoundedPanelSprite();
            _overlayImg.type = Image.Type.Sliced;
            _overlayImg.color = new Color(1f, 1f, 1f, 0f);
            _overlayImg.raycastTarget = false;
        }

        private bool IsInteractive()
        {
            if (_button == null) _button = GetComponent<Button>();
            return _button == null || _button.interactable;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hovered = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hovered = false;
            _pressed = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (IsInteractive())
            {
                _pressed = true;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _pressed = false;
        }

        private void Update()
        {
            CaptureBaseScale();
            bool active = IsInteractive();

            float targetScaleMul = 1f;
            float targetAlpha = 0f;

            if (active && _pressed)
            {
                targetScaleMul = 0.98f;
                targetAlpha = HighlightAlpha * 0.45f;
            }
            else if (active && _hovered)
            {
                targetScaleMul = HoverScale;
                targetAlpha = HighlightAlpha;
            }

            float lerpT = Mathf.Clamp01(Time.unscaledDeltaTime * 16f);
            transform.localScale = Vector3.Lerp(transform.localScale, _baseScale * targetScaleMul, lerpT);

            if (_overlayImg != null)
            {
                Color c = _overlayImg.color;
                c.a = Mathf.Lerp(c.a, targetAlpha, lerpT);
                _overlayImg.color = c;
            }
        }
    }
}
