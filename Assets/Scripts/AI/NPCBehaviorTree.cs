using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.AI
{
    /// <summary>
    /// Base behavior tree node class.
    /// </summary>
    public abstract class Node
    {
        public abstract NodeState Execute();
    }

    /// <summary>
    /// Possible states returned by behavior tree nodes.
    /// </summary>
    public enum NodeState
    {
        Success,
        Failure,
        Running
    }

    /// <summary>
    /// Composite node that executes children in sequence.
    /// </summary>
    public class Sequence : Node
    {
        private readonly List<Node> children;
        private int currentChild = 0;

        public Sequence(List<Node> children)
        {
            this.children = children;
        }

        public override NodeState Execute()
        {
            for (; currentChild < children.Count; currentChild++)
            {
                switch (children[currentChild].Execute())
                {
                    case NodeState.Running:
                        return NodeState.Running;
                    case NodeState.Failure:
                        currentChild = 0;
                        return NodeState.Failure;
                }
            }

            currentChild = 0;
            return NodeState.Success;
        }
    }

    /// <summary>
    /// Composite node that executes children until one succeeds.
    /// </summary>
    public class Selector : Node
    {
        private readonly List<Node> children;
        private int currentChild = 0;

        public Selector(List<Node> children)
        {
            this.children = children;
        }

        public override NodeState Execute()
        {
            for (; currentChild < children.Count; currentChild++)
            {
                switch (children[currentChild].Execute())
                {
                    case NodeState.Running:
                        return NodeState.Running;
                    case NodeState.Success:
                        currentChild = 0;
                        return NodeState.Success;
                }
            }

            currentChild = 0;
            return NodeState.Failure;
        }
    }

    /// <summary>
    /// Decorator node that modifies behavior based on neural network output.
    /// </summary>
    public class LearnableDecorator : Node
    {
        private readonly Node child;
        private readonly AdaptiveNNComponent adaptiveNNComponent;

        public LearnableDecorator(Node child, AdaptiveNNComponent adaptiveNNComponent)
        {
            this.child = child;
            this.adaptiveNNComponent = adaptiveNNComponent;
        }

        public override NodeState Execute()
        {
            // Get adaptation signal from neural network (0-1 range)
            float adaptationSignal = adaptiveNNComponent.GetAdaptationSignal();
            
            // Modify behavior based on signal - for example, increase chance of success
            // with higher adaptation signal
            if (Random.value < adaptationSignal)
            {
                return child.Execute();
            }
            else
            {
                // With low signal, return failure to encourage different behavior
                return NodeState.Failure;
            }
        }
    }

    /// <summary>
    /// Blackboard for sharing state between behavior tree nodes.
    /// </summary>
    public class Blackboard
    {
        private readonly Dictionary<string, object> data = new Dictionary<string, object>();

        public void Set(string key, object value)
        {
            data[key] = value;
        }

        public T Get<T>(string key)
        {
            if (data.TryGetValue(key, out object value))
            {
                return (T)value;
            }
            return default;
        }

        public bool TryGet<T>(string key, out T value)
        {
            if (data.TryGetValue(key, out object obj) && obj is T tValue)
            {
                value = tValue;
                return true;
            }
            value = default;
            return false;
        }
    }

    /// <summary>
    /// Behavior tree component for NPCs.
    /// </summary>
    public class NPCBehaviorTree : MonoBehaviour
    {
        public Node root;
        public Blackboard blackboard = new Blackboard();
        public AdaptiveNNComponent adaptiveNNComponent;

        private void Awake()
        {
            // Initialize blackboard with default values
            blackboard.Set("playerPosition", Vector3.zero);
            blackboard.Set("playerHealth", 100f);
            blackboard.Set("weaponType", 0);
            blackboard.Set("distanceToPlayer", 0f);
            blackboard.Set("recentActions", new Queue<string>());
        }

        private void Update()
        {
            if (root != null)
            {
                root.Execute();
            }
        }

        /// <summary>
        /// Update blackboard with current game state.
        /// </summary>
        public void UpdateBlackboard(Vector3 playerPosition, float playerHealth, int weaponType, float distanceToPlayer, Queue<string> recentActions)
        {
            blackboard.Set("playerPosition", playerPosition);
            blackboard.Set("playerHealth", playerHealth);
            blackboard.Set("weaponType", weaponType);
            blackboard.Set("distanceToPlayer", distanceToPlayer);
            blackboard.Set("recentActions", recentActions);
        }
    }
}