using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class PrefabData
    {
        public GameObject PlayerPrefab;
        public GameObject EnemyPrefab;
        public GameObject MainMenuPrefab;
        public GameObject LoadingScreenPrefab;
        public GameObject GameHudPrefab;
        public GameObject GameOverPrefab;
        public GameObject ArenaPrefab;

        [Header("World UI")] public GameObject WorldHealthBarPrefab;

        public GameObject HookTargetMarkerPrefab;
        public GameObject FloatingScoreTextPrefab;

        [Header("Pickups")] public GameObject HealthOrbPrefab;

        [Header("Hazards")] public GameObject PitPrefab;
        public GameObject TurretPrefab;
        public GameObject TurretBulletPrefab;

        [Header("UI")] public GameObject SettingsPanelPrefab;

        public GameObject PausePanelPrefab;
        public GameObject LevelSelectPrefab;

        [Header("Audio")] public GameObject AudioHostPrefab;

        [Header("VFX")] [Tooltip("Authored particle prefab for the ring-out burst (look + material live on the asset).")]
        public GameObject RingoutBurstPrefab;

        [Tooltip("Authored lasso prefab: the rope line + wrap ring, with their material and line style baked in.")]
        public GameObject LassoRopePrefab;

        [Tooltip("Authored particle prefab for the rope-snap burst (look + material live on the asset).")]
        public GameObject RopeSnapBurstPrefab;

        [Tooltip("Authored particle prefab for the ultimate's ground shockwave ring (look + material live on the asset).")]
        public GameObject ShockwavePrefab;
    }
}
