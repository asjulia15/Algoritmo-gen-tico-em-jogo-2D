using UnityEngine;

public class chegada : MonoBehaviour
{
    public bool chegou = false;
     void Start()
    {
       // Debug.Log("colidiu");
    }

    // Update is called once per frame
  
    private void OnTriggerEnter2D(Collider2D other)
    {
        
        // Verifica se o objeto pertence à camada 7
        if (other.gameObject.layer == 9)
        {
           chegou = true;
            Debug.Log("chegou no final : "); // Exibe a pontuação no console
            
        }
        else
        {
            chegou = false;
        }
    }
}
