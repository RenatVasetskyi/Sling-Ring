using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class UiData
    {
        [Header("HUD")] public Color HudPanelColor = new(0.06f, 0.07f, 0.1f, 0.62f);

        public Color HealthAliveColor = new(1f, 0.16f, 0.12f, 1f);
        public Color HealthEmptyColor = new(0.18f, 0.2f, 0.24f, 0.82f);
        public Color ScoreTextColor = new(1f, 0.92f, 0.4f, 1f);
        public Color WaveTextColor = new(0.92f, 0.96f, 1f, 1f);
        public Color ToastBackgroundColor = new(0.05f, 0.12f, 0.08f, 0.82f);
        public Color ToastTextColor = new(0.78f, 1f, 0.68f, 1f);
        public Color TensionBackgroundColor = new(0.06f, 0.07f, 0.1f, 0.78f);
        public Color TensionSafeColor = new(1f, 0.82f, 0.3f, 0.95f);
        public Color TensionDangerColor = new(1f, 0.22f, 0.12f, 1f);

        [Header("World Health Bar")] public Color WorldHealthAliveColor = new(1f, 0.2f, 0.12f, 1f);

        public Color WorldHealthEmptyColor = new(0.12f, 0.12f, 0.15f, 0.76f);
        public Color WorldHealthBackgroundColor = new(0.02f, 0.025f, 0.035f, 0.72f);

        [Header("Game Over")] public string WinTitle = "YOU WIN!";
        public string DefeatTitle = "GAME OVER";

        [Header("Text formats")]
        [Tooltip("Score label shared by the HUD, game-over and level-select screens. {0} is the value.")]
        public string ScoreFormat = "Score: {0}";
    }
}
