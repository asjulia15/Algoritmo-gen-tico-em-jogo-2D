using UnityEngine;
using System.IO;
using System.Text;
using System.Collections;

public class pidcomvelocidademandainformacao : MonoBehaviour
{
    float[] informacoes = new float[27]; // Tamanho 28 para incluir variáveis adicionais
    public NewMonoBehaviourScript carController;
    public raio rayScript;
    [SerializeField] float[] distances = new float[11];
    public float minDistance = 2.0f;
    [SerializeField] float newVertical;
    int newGear = 1;
    [SerializeField] float somaDosAngulos = 0f;
    [SerializeField] float somaDasDistancias = 0f;
    [SerializeField] float angulomedio;
    [SerializeField] float newHorizontal;

    // PID de direção
    [SerializeField] float kp = 0.5f;
    [SerializeField] float ki = 0.1f;
    [SerializeField] float kd = 0.2f;
    [SerializeField] float integralgiro = 0f;
    [SerializeField] float erroantigo = 0f;
    [SerializeField] float integralMax = 10f;
    float sinaldecontroledistancia;

    // PID de velocidade
    [SerializeField] float integralSpeed = 0f;
    [SerializeField] float previousSpeedError = 0f;
    [SerializeField] float integralMaxSpeed = 10f;
    [SerializeField] float maxSpeed = 10f;
    [SerializeField] float kpSpeed = 1f;
    [SerializeField] float kiSpeed = 0.1f;
    [SerializeField] float kdSpeed = 0.5f;

    [SerializeField] float desiredSpeed;
    [SerializeField] float speedError;
    float sinaldecontrolevelocidade;

    // Exportação para arquivo de texto
    private string txtFilePath;
    private StringBuilder txtContent;
    private int frameCount = 0;

    void Awake()
    {
        // Define o caminho fixo para o arquivo
        txtFilePath = @"E:\jogo\My project (1)\Assets\dados simulacao\dados.txt";
        txtContent = new StringBuilder();
        // Escreve cabeçalho com separador ';'
        txtContent.AppendLine("Frame;Tempo;Distancia0;Distancia1;Distancia2;Distancia3;Distancia4;Distancia5;Distancia6;Distancia7;Distancia8;Distancia9;Distancia10;SomaDosAngulos;SomaDasDistancias;AnguloMedio;AnguloDesejado;ErroGiro;SinalControleDistancia;IntegralGiro;DerivadaGiro;Velocidade;VelocidadeDesejada;ErroVelocidade;SinalControleVelocidade;NewVertical;IntegralSpeed;DerivadaSpeed;NewGear");

        // Verifica se o diretório existe, se não, cria
        string directory = Path.GetDirectoryName(txtFilePath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
            Debug.Log($"Diretório criado: {directory}");
        }
    }

    void Start()
    {
        carController.ChangeGear(1);
        // Inicia coroutine para exportação periódica
        StartCoroutine(WriteTextPeriodically());
    }

    void FixedUpdate()
    {
        Calculaangulos();
        gira();
        acelera();
        mandacomandos();
    }

    void Calculaangulos()
    {
        distances = rayScript.distancia;

        for (int i = 0; i < distances.Length; i++)
        {
            informacoes[i] = distances[i];
            float angulo = -75 + i * 15;
            somaDosAngulos += angulo * distances[i];
            somaDasDistancias += distances[i];
            informacoes[11] = somaDosAngulos;
            informacoes[12] = somaDasDistancias;
        }
        if (somaDasDistancias > 0)
        {
            angulomedio = -somaDosAngulos / somaDasDistancias;
            informacoes[13] = angulomedio;
        }
    }

    void gira()
    {
        const int windowSize = 5; // Tamanho da janela (número de valores para média)
         float[] setpointBuffer = new float[windowSize]; // Buffer para armazenar valores de angulodesejado
         int bufferIndex = 0; // Índice atual no buffer
         int bufferCount = 0; // Conta quantos valores foram adicionados

        float giroatual = transform.eulerAngles.z;
        float angulodesejado = giroatual + angulomedio;
        angulodesejado = (angulodesejado % 360 + 360) % 360;
        

        setpointBuffer[bufferIndex] = angulodesejado;
        bufferIndex = (bufferIndex + 1) % windowSize;
        bufferCount = Mathf.Min(bufferCount + 1, windowSize); // Evita contar além do tamanho da janela

// Calcula a média móvel
    float angulodesejado_filtrado = 0f;
    for (int i = 0; i < bufferCount; i++)
    {
        angulodesejado_filtrado += setpointBuffer[i];
    }
     angulodesejado_filtrado /= bufferCount;
     informacoes[14] = angulodesejado_filtrado;
        float errogiro = angulodesejado_filtrado - giroatual;
        if (errogiro > 180) errogiro -= 360;
        if (errogiro < -180) errogiro += 360;
        informacoes[15] = errogiro;

        integralgiro += errogiro * Time.fixedDeltaTime;
        integralgiro = Mathf.Clamp(integralgiro, -integralMax, integralMax);
        float derivadagiro = (errogiro - erroantigo) / Time.fixedDeltaTime;
        // Parâmetros do filtro de passa-baixa
    float alpha = 0.1f; // Constante de suavização (0 < alpha <= 1, menor = mais suavização)
     float derivadagiro_filtrado = 0f; // Armazena o valor filtrado (estático para persistência)

    // Aplica o filtro de passa-baixa: derivadagiro_filtrado = alpha * novo + (1 - alpha) * anterior
    derivadagiro_filtrado = alpha * derivadagiro + (1 - alpha) * derivadagiro_filtrado; 
        sinaldecontroledistancia = kp * errogiro + ki * integralgiro + kd * derivadagiro_filtrado;
        newHorizontal = Mathf.Clamp(sinaldecontroledistancia, -1f, 1f);
       // newHorizontal = sinaldecontroledistancia;
        informacoes[16] = sinaldecontroledistancia;
        informacoes[17] = integralgiro;
        informacoes[18] = derivadagiro;
        erroantigo = errogiro;

        angulomedio = 0;
        somaDasDistancias = 0;
        somaDosAngulos = 0;
    }

    void acelera()
    {
        if (carController == null || rayScript == null)
        {
            Debug.LogError("CarController ou RayScript não estão atribuídos!");
            return;
        }

        float speed = carController.speed;
        distances = rayScript.distancia;
        informacoes[19] = speed;
        desiredSpeed = Mathf.Clamp(distances[5] / 1f, 0f, maxSpeed);
        speedError = desiredSpeed - speed;
        informacoes[20] = desiredSpeed;
        informacoes[21] = speedError;
        integralSpeed += speedError * Time.fixedDeltaTime;
        integralSpeed = Mathf.Clamp(integralSpeed, -integralMaxSpeed, integralMaxSpeed);
        float derivativeSpeed = (speedError - previousSpeedError) / Time.fixedDeltaTime;
        sinaldecontrolevelocidade = kpSpeed * speedError + kiSpeed * integralSpeed + kdSpeed * derivativeSpeed;
        informacoes[22] = sinaldecontrolevelocidade;
        newVertical = Mathf.Clamp(sinaldecontrolevelocidade, -1f, 1f);
        informacoes[23] = newVertical;
        informacoes[24] = integralSpeed;
        informacoes[25] = derivativeSpeed;

        previousSpeedError = speedError;

        if (speed > 2f) carController.ChangeGear(1);
        if (speed > 3f) carController.ChangeGear(1);
        if (speed > 4f) carController.ChangeGear(1);
        if (speed > 6f) carController.ChangeGear(1);
    }

    void mandacomandos()
    {
        carController.horizontalInput = newHorizontal;
        carController.verticalInput = newVertical;
        
    }

    IEnumerator WriteTextPeriodically()
    {
        while (true)
        {
            try
            {
                // Adiciona dados ao arquivo de texto com separador ';'
                txtContent.AppendLine($"{frameCount};{Time.time};{string.Join(";", informacoes)}");
                File.WriteAllText(txtFilePath, txtContent.ToString());
                frameCount++;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Erro ao gravar no arquivo {txtFilePath}: {e.Message}");
            }
            yield return new WaitForSeconds(0.1f); // Aguarda 0,1 segundos
        }
    }

    void OnDestroy()
    {
        // Garante que o arquivo seja salvo ao destruir o objeto
        if (txtContent != null)
        {
            try
            {
                File.WriteAllText(txtFilePath, txtContent.ToString());
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Erro ao salvar arquivo ao destruir: {e.Message}");
            }
        }
    }
}