using UnityEngine;

public class raioleve : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float length = 10f; // Comprimento máximo dos raios
    [SerializeField] private int numberOfLines = 11; // Número de raios
    [SerializeField] private float angleBetweenLines = 30f; // Ângulo entre raios
    [SerializeField] private float checkInterval = 0.1f; // Intervalo de verificação (em segundos)
    [SerializeField] private LayerMask wallLayer; // Máscara de camadas (configure no Inspector para "Walls")

    public float[] distancia = new float[11]; // Array de distâncias
    private Transform myTransform; // Cache do transform
    private float timer = 0f; // Temporizador para intervalo
    private RaycastHit2D[] hits = new RaycastHit2D[1]; // Array reutilizável para NonAlloc

    void Start()
    {
        myTransform = transform; // Cache do transform
        // Inicialize distâncias com valor máximo
        for (int i = 0; i < distancia.Length; i++)
        {
            distancia[i] = length;
        }
    }

    void FixedUpdate()
    {
        timer += Time.deltaTime;
        if (timer >= checkInterval)
        {
            UpdateDistances();
            timer = 0f;
        }
    }

    void UpdateDistances()
    {
        Vector2 start = myTransform.position;
        float rotationZ = myTransform.eulerAngles.z + 15f; // Seu 'cons' como constante

        for (int i = 0; i < numberOfLines; i++)
        {
            // Calcular ângulo global
            float localAngle = i * angleBetweenLines;
            float globalAngle = localAngle + rotationZ;
            float angleInRadians = Mathf.Deg2Rad * globalAngle;

            // Direção
            Vector2 direction = new Vector2(Mathf.Cos(angleInRadians), Mathf.Sin(angleInRadians));

            // Raycast não-alocante
            int hitCount = Physics2D.RaycastNonAlloc(start, direction, hits, length, wallLayer);
            if (hitCount > 0)
            {
                distancia[i] = hits[0].distance;
#if UNITY_EDITOR // Desenhar apenas no Editor
                Debug.DrawRay(start, direction * distancia[i], Color.red);
#endif
            }
            else
            {
                distancia[i] = length; // Use o máximo em vez de 0 para "sem colisão"
#if UNITY_EDITOR
                Debug.DrawRay(start, direction * length, Color.green);
#endif
            }
        }
    }
}
