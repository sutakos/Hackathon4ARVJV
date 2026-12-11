using UnityEngine;
using UnityEngine.InputSystem;

namespace PasCache.Demo
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovements : MonoBehaviour
    {
        public float vitesse = 5f;
        private Vector2 _inputMouvement;
        private Rigidbody _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();

            _rb.freezeRotation = true;

            _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            _rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        public void OnMove(InputValue valeur)
        {
            _inputMouvement = valeur.Get<Vector2>();
        }

        private void FixedUpdate()
        {
            Vector3 direction = new Vector3(_inputMouvement.x, 0f, _inputMouvement.y);

            Vector3 velocity = direction * vitesse;
            velocity.y = _rb.linearVelocity.y;
            _rb.linearVelocity = velocity;
        }
    }
}
