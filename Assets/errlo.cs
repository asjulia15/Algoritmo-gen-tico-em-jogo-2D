using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class errlo : MonoBehaviour
{
    [Header("Parâmetros de Treinamento")]
    public int maxEpisodes = 10000;
    public float learningRate = 0.01f;
    public float discountFactor = 0.95f;
    public float epsilon = 1f;
    public float minEpsilon = 0.05f;
    public float epsilonDecay = 0.995f;
    public int batchSize = 16;
    public int trainEveryNSteps = 10;
    public int targetUpdateFrequency = 200;

    [Header("Componentes")]
    public NewMonoBehaviourScript carController;
    public raio raySensor;
    public recompensa rewardSystem;
    public penalidade penaltySystem;
    public chegada finishSystem;

    private DQNNetwork policyNet;
    private DQNNetwork targetNet;
    private List<Experience> replayBuffer = new List<Experience>();
    private int bufferCapacity = 10000;

    private float[] lastState;
    private int lastAction;
    private int episodeCount = 0;
    private int stepCount = 0;
    private bool simulationStarted = false;

    void Start()
    {
        Time.timeScale = 4f;
        Time.fixedDeltaTime = 0.02f / Time.timeScale;

        policyNet = new DQNNetwork(raySensor.numberOfLines + 2, 16, 20);
        targetNet = new DQNNetwork(raySensor.numberOfLines + 2, 16, 20);
        CopyWeightsToTargetNetwork();

        Invoke("StartSimulation", 0.5f);
    }

    void StartSimulation()
    {
        simulationStarted = true;
        carController.ChangeGear(1);
    }

    void FixedUpdate()
    {
        if (!simulationStarted || episodeCount >= maxEpisodes) return;

        float[] currentState = GetState();
        int action = ChooseAction(currentState);
        ApplyAction(action);

        float reward = CalculateReward();
        float[] newState = GetState();
        bool done = finishSystem.chegou;

        replayBuffer.Add(new Experience(currentState, action, reward, newState, done));
        if (replayBuffer.Count > bufferCapacity) replayBuffer.RemoveAt(0);

        if (stepCount % trainEveryNSteps == 0 && replayBuffer.Count >= batchSize)
        {
            TrainNetwork();
        }

        if (done)
        {
            episodeCount++;
            epsilon = Mathf.Max(minEpsilon, epsilon * epsilonDecay);
            finishSystem.chegou = false;
            ResetCar();

            if (episodeCount % targetUpdateFrequency == 0)
            {
                CopyWeightsToTargetNetwork();
            }
        }

        stepCount++;
    }

    void ResetCar()
    {
        carController.ChangeGear(-carController.currentGear);
        Invoke("StartSimulation", 0.5f);
    }

    float[] GetState()
    {
        float[] state = new float[raySensor.distancia.Length + 2];
        for (int i = 0; i < raySensor.distancia.Length; i++)
            state[i] = Mathf.Clamp(raySensor.distancia[i] / raySensor.length, 0f, 1f);

        state[^2] = Mathf.Clamp(carController.speed / 20f, 0f, 1f);
        state[^1] = Mathf.Clamp(carController.speed / 10f, -1f, 1f);
        return state;
    }

    int ChooseAction(float[] state)
    {
        if (Random.value < epsilon)
            return Random.Range(0, 20);
        return policyNet.Predict(state);
    }

    void ApplyAction(int action)
    {
        int steer = action / 4;
        int accel = action % 4;

        carController.horizontalInput = steer switch
        {
            0 => 0f,
            1 => -0.5f,
            2 => 0.5f,
            3 => -1f,
            4 => 1f,
            _ => 0f
        };

        carController.verticalInput = accel switch
        {
            0 => -1f,
            1 => 0f,
            2 => 0.5f,
            3 => 1f,
            _ => 0f
        };
    }

    float CalculateReward()
    {
        float r = 0f;
        r += Mathf.Clamp(carController.speed / 20f, 0f, 1f) * 0.2f;
        r += rewardSystem.pontospositivos * 5f;
        r -= penaltySystem.penalidadep * 5f;
        if (raySensor.distancia.Any(d => d < 0.5f)) r -= 10f;
        if (carController.speed < 0.1f) r -= 5f;
        return r;
    }

    void TrainNetwork()
    {
        var batch = replayBuffer.OrderBy(x => Random.value).Take(batchSize).ToList();
        foreach (var exp in batch)
        {
            float target = exp.reward;
            if (!exp.done)
                target += discountFactor * targetNet.GetMaxQ(exp.nextState);

            policyNet.Train(exp.state, exp.action, target, learningRate);
        }
    }

    void CopyWeightsToTargetNetwork()
    {
        targetNet.CopyFrom(policyNet);
    }

    struct Experience
    {
        public float[] state;
        public int action;
        public float reward;
        public float[] nextState;
        public bool done;

        public Experience(float[] s, int a, float r, float[] ns, bool d)
        {
            state = s;
            action = a;
            reward = r;
            nextState = ns;
            done = d;
        }
    }

    class DQNNetwork
    {
        private int inputSize, hiddenSize, outputSize;
        private float[,] w1, w2;
        private System.Random rnd = new System.Random();

        public DQNNetwork(int input, int hidden, int output)
        {
            inputSize = input;
            hiddenSize = hidden;
            outputSize = output;
            w1 = InitWeights(inputSize, hiddenSize);
            w2 = InitWeights(hiddenSize, outputSize);
        }

        public int Predict(float[] state)
        {
            float[] qValues = Forward(state);
            return qValues.ToList().IndexOf(qValues.Max());
        }

        public float GetMaxQ(float[] state)
        {
            return Forward(state).Max();
        }

        public void Train(float[] state, int action, float target, float lr)
        {
            float[] h = new float[hiddenSize];
            float[] q = new float[outputSize];
            float[] input = state;

            for (int i = 0; i < hiddenSize; i++)
                for (int j = 0; j < inputSize; j++)
                    h[i] += w1[j, i] * input[j];

            for (int i = 0; i < hiddenSize; i++)
                h[i] = Mathf.Max(0f, h[i]); // ReLU

            for (int i = 0; i < outputSize; i++)
                for (int j = 0; j < hiddenSize; j++)
                    q[i] += w2[j, i] * h[j];

            float error = target - q[action];
            for (int i = 0; i < hiddenSize; i++)
                w2[i, action] += lr * error * h[i];

            for (int i = 0; i < hiddenSize; i++)
                if (h[i] > 0f)
                    for (int j = 0; j < inputSize; j++)
                        w1[j, i] += lr * error * w2[i, action] * input[j];
        }

        public void CopyFrom(DQNNetwork other)
        {
            for (int i = 0; i < inputSize; i++)
                for (int j = 0; j < hiddenSize; j++)
                    w1[i, j] = other.w1[i, j];

            for (int i = 0; i < hiddenSize; i++)
                for (int j = 0; j < outputSize; j++)
                    w2[i, j] = other.w2[i, j];
        }

        private float[,] InitWeights(int rows, int cols)
        {
            float[,] w = new float[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    w[i, j] = (float)(rnd.NextDouble() - 0.5) * 0.1f;
            return w;
        }

        private float[] Forward(float[] input)
        {
            float[] h = new float[hiddenSize];
            float[] q = new float[outputSize];

            for (int i = 0; i < hiddenSize; i++)
                for (int j = 0; j < inputSize; j++)
                    h[i] += w1[j, i] * input[j];

            for (int i = 0; i < hiddenSize; i++)
                h[i] = Mathf.Max(0f, h[i]);

            for (int i = 0; i < outputSize; i++)
                for (int j = 0; j < hiddenSize; j++)
                    q[i] += w2[j, i] * h[j];

            return q;
        }
    }
}