using UnityEngine;

namespace Game.Enemy
{
    /// <summary>
    ///     The enemy's rigidbody and capsule across a pool cycle: armed on spawn, parked on release, and the direct
    ///     velocity writes behind being grabbed, hit and thrown.
    /// </summary>
    public sealed class EnemyBody
    {
        private const RigidbodyConstraints Upright =
            RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        private CapsuleCollider _capsule;
        private Rigidbody _rigidbody;
        private Transform _transform;

        public void Initialize(Transform transform, Rigidbody rigidbody, CapsuleCollider capsule)
        {
            _transform = transform;
            _rigidbody = rigidbody;
            _capsule = capsule;
        }

        public void ResetForSpawn()
        {
            if (_capsule != null)
                _capsule.enabled = true; // a ring-out in the previous life disabled it

            if (_rigidbody == null)
                return;

            _rigidbody.useGravity = true;
            _rigidbody.isKinematic = false;
            StopMoving();
            _rigidbody.constraints = Upright; // the ring-out tumble removes these

            // The grabbed state interpolates the body while it is held. Left on, the rigidbody would keep authoring
            // the transform against the NavMeshAgent and the enemy would spawn frozen in place.
            _rigidbody.interpolation = RigidbodyInterpolation.None;
            _transform.rotation = Quaternion.identity;
            _rigidbody.WakeUp();
        }

        public void Park()
        {
            if (_rigidbody == null)
                return;

            StopMoving();
            _rigidbody.isKinematic = false;
        }

        // A body leaving the arena must neither rest on the floor nor spin off the player who walks into it. The
        // tumble and the pit sink are driven by velocity, so nothing else needs the collider.
        public void DisableCollider()
        {
            if (_capsule != null)
                _capsule.enabled = false;
        }

        public void Halt()
        {
            _rigidbody.linearVelocity = Vector3.zero;
        }

        public void Push(Vector3 force)
        {
            Halt();
            _rigidbody.AddForce(force, ForceMode.VelocityChange);
        }

        public void Launch(Vector3 velocity)
        {
            _rigidbody.useGravity = true;
            _rigidbody.isKinematic = false;
            _rigidbody.angularVelocity = Vector3.zero;
            _rigidbody.linearVelocity = velocity;
            _rigidbody.WakeUp();
        }

        public void Follow(Vector3 targetPosition, float followSpeed)
        {
            _rigidbody.linearVelocity = (targetPosition - _transform.position) * followSpeed;
        }

        public bool TryGetBounds(out Bounds bounds)
        {
            bounds = _capsule != null ? _capsule.bounds : default;
            return _capsule != null;
        }

        private void StopMoving()
        {
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
        }
    }
}
