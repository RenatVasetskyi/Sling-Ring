using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class AudioData
    {
        [Range(0f, 1f)] public float MasterVolume = 1f;
        [Range(0f, 1f)] public float SfxVolume = 0.85f;
        public SfxEntry[] Sfx;

        [Header("Music")] [Range(0f, 1f)] public float MusicVolume = 0.45f;

        public AudioClip MenuMusic;
        public AudioClip BattleMusic;
    }
}
