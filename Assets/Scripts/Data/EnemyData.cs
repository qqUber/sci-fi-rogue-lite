using UnityEngine;

namespace SciFiRogueLite.Data
{
    /// <summary>
    /// Placeholder for enemy variant data.
    /// Will be fully implemented in Wave 2 (Plan 01-03).
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyData", menuName = "Roguelite/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Tooltip("Enemy display name")]
        public string enemyName;

        [Tooltip("Enemy variant type (Normal, Elite, Support, Tank, MiniBoss)")]
        public string variant;
    }
}
