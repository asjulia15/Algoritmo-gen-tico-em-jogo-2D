using UnityEngine;

public class penalidade : MonoBehaviour
{
    public bool bateu = false;
    [SerializeField] private int penal = 100; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       //  Debug.Log("colidiu");
    }
public int penalidadep;
    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D other)
    {
        bateu = true;
        // Verifica se o objeto pertence à camada 7
        if (other.gameObject.layer == 3)
        {
            penalidadep -= 5; // Subtrai 1 ponto
           //  Debug.Log("penalidade: " + penalidadep); // Exibe a pontuação no console
        }
    }

}
