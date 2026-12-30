using System;

namespace Data
{
    [Serializable]
    public class GroundingData
    {
        public float GroundClearance = 0.02f;
        public float DefaultProbeDistance = 8f;
        public float GroundNormalThreshold = 0.55f;
    }
}
