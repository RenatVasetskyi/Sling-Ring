using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class SfxEntry
    {
        public GameSfx Id;
        public AudioClip Clip;
        [Range(0f, 1f)] public float Volume = 1f;
        public float PitchMin = 1f;
        public float PitchMax = 1f;
    }
}
