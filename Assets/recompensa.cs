using UnityEngine;

public class recompensa : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
  public float pontospositivos; 

   [SerializeField] private NewMonoBehaviourScript carController;
    void Start()
    {
       
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
       
        // Verifica se o objeto pertence à camada 7
        if (other.gameObject.layer == 7)
        {
            
            pontospositivos += 2*carController.speed*5; // Subtrai 1 ponto
           //  Debug.Log("Pontospositivos: " + pontospositivos); // Exibe a pontuação no console
        }
    }

    


    
}
