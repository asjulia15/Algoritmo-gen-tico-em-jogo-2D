using UnityEngine;

public class iacarro : MonoBehaviour
{
   public  NewMonoBehaviourScript carController;
    // Referência ao script dos raios
    public  raio rayScript;
    [SerializeField] float[] distances = new float[10];
    // Limites para detecção de obstáculos
    public float minDistance = 2.0f; // Distância mínima para reagir
    float newVertical;
    void Update()
    {
        if (carController == null || rayScript == null)
        {
            Debug.LogError("CarController ou RayScript não estão atribuídos!");
            return;
        }
        float speed = carController.speed;
        // Pegar as distâncias dos 6 raios
         distances = rayScript.distancia; // Assumindo que é um array

        // Lógica básica da IA
        float newHorizontal = 0f;  // -1 a 1
        if(distances[5] > 4*minDistance && speed < 5){
            newVertical = 1f;
            Debug.Log("acelera"+ distances[5] + " a distancia é 0 que a minima");
        }    // 0 a 1 (ré não implementada ainda)
        else if( distances[5] > minDistance*3 && speed < 3){
            newVertical = 0.75f;
            Debug.Log("acelera 0.75"+ distances[5] + " a distancia é maior que a minima");
        }    // 0 a 1 (ré não implementada ainda)
       else if( distances[5] > minDistance*2 && speed < 2){
            newVertical = 0.5f;
            Debug.Log("acelera 0.5"+ distances[5] + " a distancia é maior que a minima");
        }    // 0 a 1 (ré não implementada ainda)
        else if( distances[5] > minDistance && speed < 1){
            newVertical = 0.2f;
            Debug.Log("acelera 0"+ distances[5] + " a distancia muito perto da minima");
        }    // 0 a 1 (ré não implementada ainda)
        int newGear = 1;
        
        // Análise dos raios (assumindo ordem: frente-esquerda, frente, frente-direita, 
        // esquerda, direita, trás)
       
            // Obstáculo à frente
            if(speed> 0)
            {
            if (distances[5] < minDistance*1.5 && distances[5] != 0 && speed < 2 )
            {
                newVertical = -1f; // Frear
                Debug.Log("freia");
               
            }
            if(distances[0]!=0 && distances[0]<minDistance)
            {
                
                newHorizontal = -0.1f;
            }
            if(distances[1]!=0 && distances[1]<minDistance)
            {
                
                newHorizontal = -0.3f;
            }
            if(distances[2]!=0 && distances[2]<minDistance)
            {
                
                newHorizontal = -0.5f;
            }
            if(distances[3]!=0 && distances[3]<minDistance)
            {
                
                newHorizontal = -0.7f;
            }
            if(distances[4]!=0 && distances[4]<minDistance)
            {
                
                newHorizontal = -0.9f;
            }
            if(distances[6]!=0 && distances[6]<minDistance)
            {
                
                newHorizontal = 0.1f;
            }
             if(distances[7]!=0 && distances[7]<minDistance)
            {
                
                newHorizontal = 0.3f;
            }
             if(distances[8]!=0 && distances[8]<minDistance)
            {
                
                newHorizontal = 0.5f;
            }
             if(distances[9]!=0 && distances[9]<minDistance)
            {
                
                newHorizontal = 0.7f;
            }
             if(distances[10]!=0 && distances[10]<minDistance)
            {
                
                newHorizontal = 0.9f;
            }
            }
            // Obstáculo à esquerda
           

            // Ajuste de marcha baseado na velocidade (exemplo simples)
            
            if (speed > 10f) newGear = 2;
            if (speed > 20f) newGear = 3;
            if (speed > 30f) newGear = 4;
            if (speed > 40f) newGear = 5;
        

        // Aplicar os valores ao script do carro
        carController.horizontalInput = newHorizontal;
        carController.verticalInput = newVertical;
        carController.currentGear = newGear;
    }
}
