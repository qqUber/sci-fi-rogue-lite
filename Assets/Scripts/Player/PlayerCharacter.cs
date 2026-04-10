using UnityEngine;
using SciFiRogueLite.Combat;

namespace SciFiRogueLite.Player
{
    /// <summary>
    /// Player character component for identity and basic state.
    /// Used as reference type for interaction system.
    /// </summary>
    public class PlayerCharacter : MonoBehaviour
    {
        public static PlayerCharacter Instance { get; private set; }

        [Header("Player Identity")]
        [SerializeField] private string playerName = "Player";

        public string PlayerName => playerName;

        public Combat.PlayerController Controller { get; private set; }

        public Combat.PlayerStats Stats { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            
            Controller = GetComponent<Combat.PlayerController>();
            Stats = GetComponent<Combat.PlayerStats>();
        }

        public Vector3 Position => transform.position;

        private HitDetection _hitDetection;

        private void Start()
        {
            _hitDetection = GetComponent<HitDetection>();
        }

        public float HealthPercentage
        {
            get
            {
                if (_hitDetection == null) return 1f;
                return _hitDetection.currentHealth / _hitDetection.maxHealth;
            }
        }
    }
}
