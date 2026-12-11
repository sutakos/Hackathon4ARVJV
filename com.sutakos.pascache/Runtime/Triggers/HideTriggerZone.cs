using System.Collections.Generic;
using UnityEngine;

namespace Sutakos.PasCache.Triggers
{
    [AddComponentMenu("PasCache/Triggers/Hide Trigger Zone")]
    public class HideTriggerZone : MonoBehaviour
    {
        public Transform player;
        public List<HideableObject> objectsToHide = new List<HideableObject>();

        private void OnTriggerEnter(Collider other)
        {
            if (!other.transform.IsChildOf(player)) return;

            foreach (HideableObject obj in objectsToHide)
                obj.Hide();
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.transform.IsChildOf(player)) return;

            foreach (HideableObject obj in objectsToHide)
                obj.Show();
        }
    }
}
