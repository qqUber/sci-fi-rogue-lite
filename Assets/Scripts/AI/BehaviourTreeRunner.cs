using UnityEngine;

namespace SciFiRogueLite.AI.BehaviourTree
{
    /// <summary>
    /// Component that runs a behavior tree for an NPC or enemy.
    /// Integrates with NPCComponent for dialogue pause/resume.
    /// </summary>
    public class BehaviourTreeRunner : MonoBehaviour
    {
        [Header("Behavior Tree")]
        [SerializeField] private NPCBehaviorTree behaviorTree;
        
        private bool _isPaused = false;
        private float _pauseTimeScale = 1f;

        /// <summary>
        /// Whether the behavior tree is currently paused.
        /// </summary>
        public bool IsPaused => _isPaused;

        private void Update()
        {
            if (_isPaused || behaviorTree == null) return;
            
            behaviorTree.root?.Execute();
        }

        /// <summary>
        /// Pause the behavior tree execution.
        /// Called by NPCComponent when dialogue starts.
        /// </summary>
        public void Pause()
        {
            if (_isPaused) return;
            
            _isPaused = true;
            _pauseTimeScale = Time.timeScale;
        }

        /// <summary>
        /// Resume the behavior tree execution.
        /// Called by NPCComponent when dialogue ends.
        /// </summary>
        public void Resume()
        {
            if (!_isPaused) return;
            
            _isPaused = false;
        }

        /// <summary>
        /// Get the behavior tree component.
        /// </summary>
        public NPCBehaviorTree GetBehaviorTree() => behaviorTree;

        /// <summary>
        /// Set a new behavior tree to run.
        /// </summary>
        public void SetBehaviorTree(NPCBehaviorTree tree)
        {
            behaviorTree = tree;
        }
    }
}
