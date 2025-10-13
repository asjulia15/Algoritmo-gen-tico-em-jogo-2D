using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public recompensa pon ;
    
    public chegada chega;
     public penalidade pena ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   [SerializeField] private float baseMoveForce = 40f;      // Velocidade de movimento
    [SerializeField] private float rotationSpeed = 100f; // Velocidade de rotação
    [SerializeField] private float maxTurnAngle = 360f;   // Limite de 20 graus
    [SerializeField] private float baseDrag = 0.001f;
    [SerializeField] private float dragMultiplier = 0.001f;
    [SerializeField] private float brakeForce = 40f;
    [SerializeField] private bool isBraking;
   [SerializeField] float speedmostrada ;
   [SerializeField] private float[] gearRatios = { 0.8f, 1f, 1.2f, 1.4f, 1.6f }; // Multiplicadores de força por marcha
    private Rigidbody2D rb;
    [SerializeField] bool controladoporia;
    public float horizontalInput;  // Input horizontal (esquerda/direita)
    public float verticalInput;    // Input vertical (frente/trás)
    public int currentGear;    // Começa na marcha neutra (índice 2 = 1.0x força)
    private float currentMoveForce; // Força atual ajustada pela marcha
    public float speed ;

   public float pontuacao;
    public float temposimulacao;
    void Start()
    {
        Time.timeScale = 1;
        // Pega o componente Rigidbody2D
        rb = GetComponent<Rigidbody2D>();
        
        // Configurações recomendadas para o Rigidbody2D
        rb.gravityScale = 0f; // Sem gravidade em um jogo 2D de corrida
        rb.freezeRotation = false; // Permitir rotação controlada pelo script
    }
    void Awake()
    {
        // Ajusta o fixedDeltaTime para manter a física estável
        Time.fixedDeltaTime = 0.02f / Time.timeScale;
    }

    void Update()
    {
          if (Input.GetKeyDown(KeyCode.L)) // Diminuir marcha
            Time.timeScale = 8;
             if (Input.GetKeyDown(KeyCode.Z)) // Diminuir marcha
            Time.timeScale = 20;
            if (Input.GetKeyDown(KeyCode.K)) // Diminuir marcha
            Time.timeScale = 1;
             if (Input.GetKeyDown(KeyCode.P)) // Diminuir marcha
            Time.timeScale = 4;
        if (chega.chegou == true)
        {
            pontuacao = 0;
            pon.pontospositivos = 0;
            pena.penalidadep = 0;
            Debug.Log("chegou");
        }
        
        
        pontuacao = pon.pontospositivos+pena.penalidadep+penalparado;

        

            // Pegar os inputs do jogador
            if (controladoporia == false)
            {
                horizontalInput = Input.GetAxisRaw("Horizontal"); // A/D ou setas esquerda/direita
                verticalInput = Input.GetAxisRaw("Vertical");     // W/S ou setas cima/baixo
            }
        if (Input.GetKeyDown(KeyCode.Q)) // Diminuir marcha
            ChangeGear(-1);
        if (Input.GetKeyDown(KeyCode.E) ) // Aumentar marcha
            ChangeGear(1);
            speedmostrada = speed*6;
    }
 public    float penalparado;
    void FixedUpdate()
    {
        // Movimentação e rotação usando física
        MoveCar();
        RotateCar();
        AdjustVelocityDirection();
        ApplyBrake();
        UpdateDrag();
        if (rb.linearVelocity.magnitude < 2)
        { penalparado = penalparado - 0.0001f; }
        else
        {
            penalparado = 0;
        }
        
    }

    void MoveCar()
    {
        // Calcula a direção de movimento baseada na rotação atual
        if(verticalInput > 0)
        {
            Vector2 aceleracao = transform.up * verticalInput * currentMoveForce * Time.fixedDeltaTime;
            rb.AddForce(aceleracao);
        }
        if(verticalInput<0)
        {
            isBraking = true;
        }
        else
        {
            isBraking = false;
        }
        
        // Aplica a velocidade ao Rigidbody2D
        
        
    }
    public void ChangeGear(int direction)
    {
        // Altera a marcha e atualiza a força
        int newGear = currentGear + direction;
        if (newGear >= 0 && newGear < gearRatios.Length)
        {
            currentGear = newGear;
            currentMoveForce = baseMoveForce * gearRatios[currentGear];
            Debug.Log("Marcha atual: " + (currentGear + 1)); // Mostra a marcha (1 a 5)
        }
    }
    void ApplyBrake()
    {
        if (isBraking)
        {  
            // Aplica uma força oposta à direção do movimento
            Vector2 brakeForceDirection = -rb.linearVelocity.normalized;
            rb.AddForce(brakeForceDirection * brakeForce* Time.fixedDeltaTime);
        }
        
    }
    void UpdateDrag()
    {
        // Calcula o arrasto baseado na velocidade atual
        speed = rb.linearVelocity.magnitude;
        rb.linearDamping = baseDrag + (speed * dragMultiplier/10);
    }

   

    void RotateCar()
    {
        // Calcula a rotação desejada
        float rotation = -horizontalInput * rotationSpeed * Time.fixedDeltaTime; // Negativo para direção natural
        
        // Obtém o ângulo atual do Rigidbody2D
        float currentAngle = NormalizeAngle(rb.rotation);
        
        // Limita o ângulo entre -20 e 20 graus
        float targetAngle = Mathf.Clamp(currentAngle + rotation, -maxTurnAngle, maxTurnAngle);
        
        // Aplica a rotação ao Rigidbody2D
        rb.MoveRotation(targetAngle);
    }

void AdjustVelocityDirection()
    {
        // Pega a velocidade atual do Rigidbody2D
        Vector2 currentVelocity = rb.linearVelocity;
        if (currentVelocity.magnitude > 0.1f) // Só ajusta se houver movimento significativo
        {
            // Direção desejada baseada na rotação atual do carro
            Vector2 targetDirection = transform.up;
            
            // Calcula o ângulo entre a velocidade atual e a direção das rodas
            float angleDifference = Vector2.SignedAngle(currentVelocity.normalized, targetDirection);
            
            // Ajusta gradualmente a direção da velocidade para alinhar com as rodas
            float adjustmentSpeed = 15f; // Velocidade de ajuste (pode ser ajustado)
            Vector2 newVelocity = Vector2.Lerp(currentVelocity, 
                                             currentVelocity.magnitude * targetDirection, 
                                             Time.fixedDeltaTime * adjustmentSpeed);
            
            rb.linearVelocity = newVelocity;
        }
    }
    // Função para normalizar o ângulo entre -180 e 180
    float NormalizeAngle(float angle)
    {
        while (angle > 180f) angle -= 360f;
        while (angle < -180f) angle += 360f;
        return angle;
    }
}
