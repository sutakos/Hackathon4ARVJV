using System.Collections.Generic;
using UnityEngine;

namespace Sutakos.PasCache.Triggers
{
    [AddComponentMenu("PasCache/Triggers/Occlusion Detector")]
    public class OcclusionDetector : MonoBehaviour
    {
        [Tooltip("Objects that must always stay visible (the player...).")]
        public List<Transform> targets = new List<Transform>();

        private List<HideableObject> hiddenLastFrame = new List<HideableObject>();

        private void Update()
        {
            List<HideableObject> hiddenThisFrame = new List<HideableObject>();

            foreach (Transform target in targets)
            {
                if (target == null) continue;

                Vector3 direction = target.position - transform.position;
                RaycastHit[] hits = Physics.RaycastAll(transform.position, direction, direction.magnitude,
                                                       Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

                foreach (RaycastHit hit in hits)
                {
                    HideableObject obj = hit.collider.GetComponent<HideableObject>();
                    if (obj == null || !obj.hideFromCamera) continue;

                    obj.Hide();
                    hiddenThisFrame.Add(obj);
                }
            }

            foreach (HideableObject obj in hiddenLastFrame)
            {
                if (obj != null && !hiddenThisFrame.Contains(obj))
                    obj.Show();
            }

            hiddenLastFrame = hiddenThisFrame;
        }
    }
}
