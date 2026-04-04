using UnityEngine;
using System;

namespace SciFiRogueLite.AI
{
    /// <summary>
    /// Neural network component for behavior adaptation.
    /// Uses Unity Barracuda for inference.
    /// </summary>
    public class AdaptiveNNComponent : MonoBehaviour, IDisposable
    {
        // Observation parameters
        private const int ACTION_HISTORY_LENGTH = 10;
        private const int OBSERVATION_SIZE = ACTION_HISTORY_LENGTH + 4; // actions + health + weapon + distance + time
        
        // Output signals
        public float AggressionSignal { get; private set; } = 0.5f;
        public float DefensivenessSignal { get; private set; } = 0.5f;
        public float ExplorationSignal { get; private set; } = 0.5f;
        
        // For demonstration purposes - in a real implementation, this would use a trained model
        private bool modelLoaded = false;
        private float[] mockWeights = new float[OBSERVATION_SIZE * 3]; // 3 output signals
        
        private void Awake()
        {
            InitializeMockModel();
        }
        
        private void InitializeMockModel()
        {
            // Initialize with some random weights for demonstration
            System.Random rand = new System.Random();
            for (int i = 0; i < mockWeights.Length; i++)
            {
                mockWeights[i] = (float)(rand.NextDouble() * 2 - 1); // -1 to 1 range
            }
            modelLoaded = true;
        }
        
        /// <summary>
        /// Update behavior based on current observation.
        /// </summary>
        public void UpdateBehavior(float[] observation)
        {
            if (!modelLoaded || observation == null || observation.Length != OBSERVATION_SIZE)
            {
                // Fallback to default behavior
                AggressionSignal = 0.5f;
                DefensivenessSignal = 0.5f;
                ExplorationSignal = 0.5f;
                return;
            }
            
            // Simple mock neural network computation
            // In reality, this would be: output = activation(weights * input + bias)
            float aggressionSum = 0f;
            float defensivenessSum = 0f;
            float explorationSum = 0f;
            
            for (int i = 0; i < observation.Length; i++)
            {
                aggressionSum += observation[i] * mockWeights[i];
                defensivenessSum += observation[i] * mockWeights[i + OBSERVATION_SIZE];
                explorationSum += observation[i] * mockWeights[i + 2 * OBSERVATION_SIZE];
            }
            
            // Apply sigmoid activation to get 0-1 range
            AggressionSignal = Sigmoid(aggressionSum);
            DefensivenessSignal = Sigmoid(defensivenessSum);
            ExplorationSignal = Sigmoid(explorationSum);
        }
        
        private float Sigmoid(float x)
        {
            return 1f / (1f + Mathf.Exp(-x));
        }
        
        /// <summary>
        /// Get the primary adaptation signal (for behavior tree decorator).
        /// </summary>
        public float GetAdaptationSignal()
        {
            // Return aggression signal as primary adaptation signal
            return AggressionSignal;
        }
        
        /// <summary>
        /// Train the model with new data (not implemented in this mock).
        /// </summary>
        public void TrainModel(byte[] trainingData)
        {
            // In a real implementation, this would update the neural network weights
            // For now, we'll just modify the mock weights slightly
            if (trainingData != null && trainingData.Length > 0)
            {
                System.Random rand = new System.Random(trainingData[0]);
                for (int i = 0; i < mockWeights.Length; i++)
                {
                    mockWeights[i] += (float)(rand.NextDouble() * 0.1 - 0.05); // Small adjustment
                }
            }
        }
        
        /// <summary>
        /// Save the model to a file (not implemented in this mock).
        /// </summary>
        public void SaveModel(string path)
        {
            // In a real implementation, this would serialize the neural network
            Debug.Log($"Saving model to {path} (not implemented in mock)");
        }
        
        /// <summary>
        /// Load the model from a file (not implemented in this mock).
        /// </summary>
        public void LoadModel(string path)
        {
            // In a real implementation, this would deserialize the neural network
            Debug.Log($"Loading model from {path} (not implemented in mock)");
            InitializeMockModel(); // Re-initialize for demo
        }
        
        public void Dispose()
        {
            // Clean up any resources
            modelLoaded = false;
        }
    }
}