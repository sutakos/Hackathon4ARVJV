using UnityEngine;
using UnityEngine.Events;

namespace Sutakos.PasCache
{
    [AddComponentMenu("PasCache/Hideable Object")]
    [RequireComponent(typeof(Renderer))]
    public class HideableObject : MonoBehaviour
    {
        public enum Mode { Opacity, Scale }

        [Header("Effect")]
        [Tooltip("Opacity: the object becomes transparent. Scale: the object shrinks down to the ground.")]
        public Mode mode = Mode.Scale;
        [Tooltip("Opacity when the object is hidden (Opacity mode).")]
        [Range(0f, 1f)] public float hiddenOpacity = 0.3f;
        [Tooltip("Height when the object is hidden, 0.1 = 10% of its height (Scale mode).")]
        [Range(0.01f, 1f)] public float hiddenHeight = 0.1f;

        [Tooltip("If checked, the OcclusionDetector (camera) can hide this object when it blocks the view.\nUncheck it for objects controlled by other triggers (e.g. a roof hidden by a trigger zone).")]
        public bool hideFromCamera = true;

        [Tooltip("URP disables shadows on Transparent materials.\nCheck this to force the object to cast a shadow (visible in Play mode).")]
        public bool castShadows = true;

        [Header("Animation")]
        [Tooltip("Duration of the transition, in seconds.")]
        public float duration = 0.2f;
        [Tooltip("Shape of the transition (ease in, ease out, bounce...).")]
        public AnimationCurve curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Events (sound, VFX...)")]
        public UnityEvent onHide;
        public UnityEvent onShow;

        private float progress = 0f;
        private bool isHidden = false;
        private bool isTransparent;

        private Renderer rend;
        private BoxCollider box;

        private Color startColor;
        private Vector3 startPosition;
        private Vector3 startScale;
        private float startBottom;
        private Vector3 startBoxSize;
        private Vector3 startBoxCenter;

        public bool IsHidden => isHidden;

        private void Awake()
        {
            rend = GetComponent<Renderer>();
            box = GetComponent<BoxCollider>();

            isTransparent = rend.sharedMaterial.renderQueue >= 3000;

            startPosition = transform.position;
            startScale = transform.localScale;
            startBottom = rend.bounds.min.y;

            if (isTransparent)
            {
                startColor = rend.material.color;

                rend.material.SetShaderPassEnabled("ShadowCaster", castShadows);
            }

            if (box != null)
            {
                startBoxSize = box.size;
                startBoxCenter = box.center;
            }
        }

        public void Hide()
        {
            if (!isTransparent || isHidden) return;
            isHidden = true;
            onHide.Invoke();
        }

        public void Show()
        {
            if (!isHidden) return;
            isHidden = false;
            onShow.Invoke();
        }

        public void Toggle()
        {
            if (isHidden) Show();
            else Hide();
        }

        private void Update()
        {
            float target = isHidden ? 1f : 0f;
            if (progress == target) return;

            progress = Mathf.MoveTowards(progress, target, Time.deltaTime / duration);

            float t = curve.Evaluate(progress);

            if (mode == Mode.Opacity) ApplyOpacity(t);
            else ApplyHeight(t);
        }

        private void ApplyOpacity(float t)
        {
            Color color = startColor;
            color.a = Mathf.Lerp(startColor.a, hiddenOpacity, t);
            rend.material.color = color;
        }

        private void ApplyHeight(float t)
        {
            float ratio = Mathf.Lerp(1f, hiddenHeight, t);

            transform.position = startPosition;
            transform.localScale = new Vector3(startScale.x, startScale.y * ratio, startScale.z);

            float gap = startBottom - rend.bounds.min.y;
            transform.position += Vector3.up * gap;

            if (box != null)
            {
                box.size = new Vector3(startBoxSize.x, startBoxSize.y / ratio, startBoxSize.z);
                box.center = new Vector3(startBoxCenter.x, startBoxCenter.y / ratio - gap / transform.lossyScale.y, startBoxCenter.z);
            }
        }
    }
}
