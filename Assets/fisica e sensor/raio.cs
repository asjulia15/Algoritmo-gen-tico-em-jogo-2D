using UnityEngine;

public class raio : MonoBehaviour
{
  
    // Start is called once before the first execution of Update after the MonoBehaviour is created

// Defina o comprimento das linhas
       public float length;
    public float[] distancia = new float [11];
        // Número total de linhas
       public int numberOfLines = 11;

        // Ângulo entre as linhas em graus
       public float angleBetweenLines = 30f;
public int cons = 30;

public int macaracamada = 7;
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
    
        // Define o ponto inicial das linhas
        Vector2 start = transform.position;

        

        for (int i = 0; i < numberOfLines; i++)
        {
            // Calcular o ângulo local em graus
            float localAngle = i * angleBetweenLines;

            // Somar o ângulo de rotação do objeto
            float globalAngle = localAngle + transform.eulerAngles.z + cons;

            // Converter o ângulo global para radianos
            float angleInRadians = Mathf.Deg2Rad * globalAngle;

            // Determinar a direção usando seno e cosseno
            Vector2 direction = new Vector2(Mathf.Cos(angleInRadians), Mathf.Sin(angleInRadians));

            // Calcular o ponto final da linha
            Vector2 end = start + direction * length;
             RaycastHit2D hit = Physics2D.Raycast(start, direction, length, macaracamada << macaracamada); // Máscara = 1
            if (hit.collider != null)
            {
                Debug.DrawRay(start, direction * hit.distance, Color.red); // Desenha o Raycast no editor
             //  Debug.Log($"Raycast {i + 1} - Distância: {hit.distance}");
                distancia[i] = hit.distance;
            }
            else
            {
                distancia[i] = 0;
                Debug.DrawRay(start, direction * length, Color.green); // Desenha o Raycast se não houver colisão
            }

            // Desenhar a linha
           

        }
    }
}
