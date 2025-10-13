using UnityEngine;

public class player : MonoBehaviour
{public float acceleration = 20f; // Força de aceleração
    public float steering = 5f;     // Força de direção
    private Rigidbody2D rb;
    private float inputHorizontal;
    private float inputVertical;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        inputHorizontal = Input.GetAxis("Horizontal"); // Esquerda/Direita
        inputVertical = Input.GetAxis("Vertical");     // Frente/Trás
    }

    void FixedUpdate()
    {
        // Aplica força para acelerar
        Vector2 forward = transform.up;
        rb.AddForce(forward * inputVertical * acceleration);

        // Ajusta direção (rotação das rodas)
        rb.angularVelocity = -inputHorizontal * steering;

        // Simula o efeito de direcionamento mesmo sem aceleração
        if (inputVertical == 0) // Caso o jogador não esteja acelerando
        {
            Vector2 currentVelocity = rb.linearVelocity; // Obtém a velocidade atual
            float currentSpeed = currentVelocity.magnitude; // Calcula a magnitude da velocidade
            Vector2 newDirection = transform.up; // Direção baseada na rotação atual
            rb.linearVelocity = newDirection * currentSpeed; // Redefine a velocidade na nova direção
        }
    }




}
