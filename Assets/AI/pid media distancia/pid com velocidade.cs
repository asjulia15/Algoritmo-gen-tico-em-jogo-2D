using UnityEngine;

public class pidcomvelocidade : MonoBehaviour
{

    public controladorpid carController;
    public raio rayScript;
    [SerializeField] float[] distances = new float[11]; // Ajustado para 11, conforme o script raio
    public float minDistance = 2.0f;
  [SerializeField]   float newVertical;
    int newGear = 1;
    [SerializeField] float somaDosAngulos = 0f;
    [SerializeField] float somaDasDistancias = 0f;
    [SerializeField] float angulomedio;
    [SerializeField]  float newHorizontal;

    // PID de direção
    [SerializeField] float kp = 0.5f;
    [SerializeField] float ki = 0.1f;
    [SerializeField] float kd = 0.2f;
   [SerializeField]   float integralgiro = 0f;
   [SerializeField]   float erroantigo = 0f;
    [SerializeField]  float integralMax = 10f;

    // PID de velocidade
   [SerializeField]   float integralSpeed = 0f;
    [SerializeField]  float previousSpeedError = 0f;
  [SerializeField]    float integralMaxSpeed = 10f;
   [SerializeField]   float maxSpeed = 10f;
   [SerializeField]   float kpSpeed = 1f;
    [SerializeField]  float kiSpeed = 0.1f;
    [SerializeField]  float kdSpeed = 0.5f;

   [SerializeField] float desiredSpeed;
   [SerializeField] float speedError;    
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
            float angulo = -75 + i * 15; // Ângulos de -75° a 75°
            somaDosAngulos += angulo * distances[i] * distances[i] * distances[i] * distances[i];
            somaDasDistancias += distances[i] * distances[i] * distances[i] * distances[i];
        }
        if (somaDasDistancias > 0)
        {
            angulomedio = -somaDosAngulos / somaDasDistancias;
        }
    }

    void gira()
    {
        float giroatual = transform.eulerAngles.z;
        float angulodesejado = giroatual + angulomedio;
        angulodesejado = (angulodesejado % 360 + 360) % 360;

        float errogiro = angulodesejado - giroatual;
        if (errogiro > 180) errogiro -= 360;
        if (errogiro < -180) errogiro += 360;

        integralgiro += errogiro * Time.fixedDeltaTime;
        integralgiro = Mathf.Clamp(integralgiro, -integralMax, integralMax);
        float derivadagiro = (errogiro - erroantigo) / Time.fixedDeltaTime;
        newHorizontal = kp * errogiro + ki * integralgiro + kd * derivadagiro;
        newHorizontal = Mathf.Clamp(newHorizontal, -1f, 1f);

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

         desiredSpeed = Mathf.Clamp(distances[5] / 1f, 0f, maxSpeed);
         speedError = desiredSpeed - speed;

        integralSpeed += speedError * Time.fixedDeltaTime;
        integralSpeed = Mathf.Clamp(integralSpeed, -integralMaxSpeed, integralMaxSpeed);
        float derivativeSpeed = (speedError - previousSpeedError) / Time.fixedDeltaTime;
        float outputSpeed = kpSpeed * speedError + kiSpeed * integralSpeed + kdSpeed * derivativeSpeed;

        newVertical = Mathf.Clamp(outputSpeed, -1f, 1f);
        previousSpeedError = speedError;

       

        if (speed > 2f) newGear = 2;
        if (speed > 3f) newGear = 3;
        if (speed > 4f) newGear = 4;
        if (speed > 6f) newGear = 5;
    }

    void mandacomandos()
    {
        carController.horizontalInput = newHorizontal;
        carController.verticalInput = newVertical;
        carController.currentGear = newGear;
    }

}
