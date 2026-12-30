using System;
using System.Collections.Generic;
using UnityEngine;

namespace Data
{
    /// <summary>
    ///     The single config facade injected into virtually every gameplay system. Holds five swappable
    ///     sub-config assets (player / enemy / combat / level / presentation) and re-exposes their contents
    ///     through read-only pass-through properties, so consumers keep one dependency and never know the
    ///     data is split across assets. Values live in the .asset files — changing a C# field default only
    ///     affects newly created assets.
    /// </summary>
    [CreateAssetMenu(fileName = "Game Settings", menuName = "Sling Ring/Game Settings")]
    public class GameSettings : ScriptableObject
    {
        [Header("Bootstrap")] public int TargetFrameRate = 120;

        public string MainMenuSceneName = SceneName.MainMenu;
        public string GameSceneName = SceneName.Game;
        public float MinLoadingScreenTime = 0.35f;

        [Header("Core")] public GroundingData Grounding = new();

        public PrefabData Prefabs;

        [Header("Sub-Configs")] [SerializeField]
        private PlayerConfig _player;

        [SerializeField] private EnemyConfig _enemy;
        [SerializeField] private CombatConfig _combat;
        [SerializeField] private LevelConfig _level;
        [SerializeField] private PresentationConfig _presentation;

        [NonSerialized] private Dictionary<EnemyTypeId, EnemyTypeData> _enemyTypeCache;

        public PlayerData PlayerData => _player.Data;
        public PlayerVisualData PlayerVisuals => _player.Visuals;
        public EnemyData EnemyData => _enemy.Data;
        public EnemyTypeData[] EnemyTypes => _enemy.Types;
        public SlingshotData SlingshotData => _combat.Slingshot;
        public ComboData ComboData => _combat.Combo;
        public SlowMoData SlowMoData => _combat.SlowMo;
        public PitData PitData => _combat.Pit;
        public SuperData SuperData => _combat.Super;
        public FeelData Feel => _combat.Feel;
        public SpawnData SpawnData => _level.Spawn;
        public SpawnAreaData SpawnAreaData => _level.SpawnArea;
        public TurretData TurretData => _level.Turret;
        public LevelDefinition[] Levels => _level.Levels;
        public SurvivalData SurvivalData => _level.Survival;
        public StarThresholdData StarThresholds => _level.StarThresholds;
        public WaveData[] Waves => _level.Waves;
        public PickupData PickupData => _level.Pickup;
        public PoolData PoolData => _level.Pool;
        public VfxData Vfx => _presentation.Vfx;
        public CameraData CameraData => _presentation.Camera;
        public UiData Ui => _presentation.Ui;
        public AudioData AudioData => _presentation.Audio;
        public HapticData Haptics => _presentation.Haptics;
        public OnboardingData Onboarding => _presentation.Onboarding;

        public EnemyTypeData GetEnemyType(EnemyTypeId id)
        {
            if (_enemyTypeCache == null)
            {
                _enemyTypeCache = new Dictionary<EnemyTypeId, EnemyTypeData>();

                if (EnemyTypes != null)
                {
                    foreach (EnemyTypeData type in EnemyTypes)
                    {
                        if (type != null)
                            _enemyTypeCache.TryAdd(type.Id, type);
                    }
                }
            }

            return _enemyTypeCache.TryGetValue(id, out EnemyTypeData found) ? found : EnemyTypeData.Default;
        }
    }
}
