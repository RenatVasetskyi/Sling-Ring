using Data;
using UnityEngine;

namespace Game.Common
{
    /// <summary>
    ///     Finds the ground under an actor and snaps the actor onto it. The tuning (<see cref="GroundingData" />) is
    ///     passed in per call. An enemy without a NavMeshAgent probes on every physics step, so the ray writes into a
    ///     shared buffer and the ground mask is built without <c>LayerMask.GetMask</c>, which allocates its params
    ///     array each time.
    /// </summary>
    public static class ActorGroundingUtility
    {
        private const string GroundLayerName = "Ground";
        private static readonly RaycastHit[] HitBuffer = new RaycastHit[16];

        public static float GetBottomOffset(Transform actor)
        {
            if (actor == null)
                return 0f;

            CapsuleCollider capsule = actor.GetComponent<CapsuleCollider>();

            if (capsule == null)
                return 0f;

            float scaledHeight = capsule.height * Mathf.Abs(actor.lossyScale.y);
            float scaledCenterY = capsule.center.y * actor.lossyScale.y;

            return Mathf.Max(0f, scaledHeight * 0.5f - scaledCenterY);
        }

        public static bool IsGroundCollider(Collider collider)
        {
            if (collider == null)
                return false;

            return (GetGroundMask() & (1 << collider.gameObject.layer)) != 0;
        }

        public static bool SnapToGround(Transform actor, GroundingData grounding, float probeDistance = -1f,
            float groundClearance = -1f)
        {
            if (!TryGetGroundedPosition(actor, grounding, probeDistance, groundClearance, out Vector3 groundedPosition))
                return false;

            actor.position = groundedPosition;
            return true;
        }

        public static bool TryGetGroundedPosition(Transform actor, GroundingData grounding, float probeDistance,
            float groundClearance, out Vector3 groundedPosition)
        {
            groundedPosition = default;
            ResolveProbeParameters(grounding, ref probeDistance, ref groundClearance);

            if (actor == null)
                return false;

            int hitCount = CastGroundProbe(actor, probeDistance, groundClearance, out float bottomOffset);

            if (!TryFindNearestGroundHit(actor, grounding, hitCount, out RaycastHit bestHit))
                return false;

            groundedPosition = BuildGroundedPosition(actor, bestHit, bottomOffset, groundClearance);
            return true;
        }

        private static Vector3 BuildGroundedPosition(Transform actor, RaycastHit hit, float bottomOffset,
            float groundClearance)
        {
            Vector3 position = actor.position;
            position.y = hit.point.y + bottomOffset + groundClearance;
            return position;
        }

        private static int CastGroundProbe(Transform actor, float probeDistance, float groundClearance,
            out float bottomOffset)
        {
            bottomOffset = GetBottomOffset(actor);
            Vector3 origin = actor.position + Vector3.up * (bottomOffset + probeDistance * 0.5f);
            float distance = probeDistance + bottomOffset + Mathf.Abs(groundClearance);
            return Physics.RaycastNonAlloc(origin, Vector3.down, HitBuffer, distance, GetGroundMask(),
                QueryTriggerInteraction.Ignore);
        }

        // Without a Ground layer in the project every collider counts as ground.
        private static int GetGroundMask()
        {
            int layer = LayerMask.NameToLayer(GroundLayerName);
            return layer < 0 ? ~0 : 1 << layer;
        }

        private static bool IsValidGroundHit(Transform actor, GroundingData grounding, RaycastHit hit)
        {
            if (hit.collider == null || hit.normal.y <= grounding.GroundNormalThreshold)
                return false;

            return IsGroundCollider(hit.collider) && !hit.collider.transform.IsChildOf(actor);
        }

        private static void ResolveProbeParameters(GroundingData grounding, ref float probeDistance,
            ref float groundClearance)
        {
            if (probeDistance < 0f)
                probeDistance = grounding.DefaultProbeDistance;

            if (groundClearance < 0f)
                groundClearance = grounding.GroundClearance;
        }

        private static bool TryFindNearestGroundHit(Transform actor, GroundingData grounding, int hitCount,
            out RaycastHit bestHit)
        {
            bestHit = default;
            float bestDistance = float.MaxValue;
            bool foundGround = false;

            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit hit = HitBuffer[i];

                if (!IsValidGroundHit(actor, grounding, hit))
                    continue;

                if (hit.distance >= bestDistance)
                    continue;

                bestDistance = hit.distance;
                bestHit = hit;
                foundGround = true;
            }

            return foundGround;
        }
    }
}
