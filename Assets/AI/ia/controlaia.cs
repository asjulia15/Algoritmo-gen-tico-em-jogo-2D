using UnityEngine;

public class controlaia : MonoBehaviour
{
    [SerializeField] private NewMonoBehaviourScript carController;
    [SerializeField] private raio rayScript;
     private redeneural neuralNetwork;
    [SerializeField] private int entrada;
    [SerializeField] private int oculto = 20; // Valor padrão para camada oculta
    [SerializeField] private int saida = 2;   // Valor padrão para saídas
    [SerializeField]private float horizontalInput;
   [SerializeField] private float verticalInput;
    [SerializeField] private float ponto;
    void Start()
    {
        // Verificar se rayScript está atribuído
        if (rayScript == null)
        {
            Debug.LogError("rayScript não está atribuído no Inspector!");
            return;
        }

        // Definir o tamanho da entrada com base no array distancia
        entrada = rayScript.distancia.Length;
        // Inicializar a rede neural
        neuralNetwork = new redeneural(entrada, oculto, saida);
    }

    void FixedUpdate()
    {
        ponto = carController.pontuacao ;
        if (rayScript != null && carController != null && neuralNetwork != null)
        {
            // Calcular os inputs para a rede neural
            float[] inputs = new float[entrada];
            for (int i = 0; i < entrada; i++)
            {
                // Normalizar as distâncias entre 0 e 1
                inputs[i] = rayScript.distancia[i] / rayScript.length;
            }

            // Obter as saídas da rede neural
            float[] outputs = neuralNetwork.FeedForward(inputs);
            horizontalInput = outputs[0]*-1; // Entre -1 e 1
            verticalInput = outputs[1];   // Entre -1 e 1

            // Enviar comandos ao carro
            MandaComandos();
        }
    }

    void MandaComandos()
    {
        carController.horizontalInput = horizontalInput;
        carController.verticalInput = verticalInput;
    }
}
