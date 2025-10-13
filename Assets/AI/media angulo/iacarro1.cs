using UnityEngine;

public class iacarro1 : MonoBehaviour
{
   public  NewMonoBehaviourScript carController;
    // Referência ao script dos raios
    public  raio rayScript;
    [SerializeField] float[] distances = new float[10];
    // Limites para detecção de obstáculos
    public float minDistance = 2.0f; // Distância mínima para reagir
    float newVertical;
    int newGear = 1;
   [SerializeField] float somaDosAngulos = 0f;
   [SerializeField] float contador = 0f;
   [SerializeField] float angulomedio;
   [SerializeField] float angulomedioantigo;
   [SerializeField] float tempoacao;
   [SerializeField] float contatempo;
     float newHorizontal ; // -1 a 1
    float tempoparaexecutar = 0;
     void FixedUpdate()
     {
        
       Calculaangulos();
       gira();
       acelera();
       mandacomandos();
       
     }
     void Calculaangulos()
     {
           for (int i = 0; i < distances.Length; i++)
            {
                
           
            float angulo = -75 + i * 15; // Supondo que os ângulos vão de -75° a 75° com passos de 15°
            somaDosAngulos += angulo * distances[i]* distances[i]* distances[i]* distances[i];
            contador += distances[i]* distances[i]* distances[i]* distances[i];
            
            }
            if(contador>0)
            {
            angulomedio = somaDosAngulos / contador;
            contador = 0;
            somaDosAngulos = 0;
            }
         Debug.Log("angulo medio é "+ angulomedio+" angulo medio antigo é "+ angulomedioantigo);
     }
     void gira()
     {
        
         if(angulomedio > 4 )
            {
                
                newHorizontal = -1f;
                contatempo = Time.deltaTime;
                 Debug.Log(" virou para a esquerda pois o angulo é  "+ angulomedio +" so angulo medio antigo é "+angulomedioantigo + "com a força de" + newHorizontal);
               
                somaDosAngulos = 0;
                contador = 0;
                angulomedio = 0;
                contatempo = 0;
            
            }
            if(angulomedio < -4 )
            {
                
               newHorizontal = 1f;
                Debug.Log(" virou para a direita pois o angulo é  "+ angulomedio +" so angulo medio antigo é "+angulomedioantigo + "com a força de" + newHorizontal);
               
                contatempo = Time.deltaTime;
                
                somaDosAngulos = 0;
                angulomedio = 0;
                contatempo = 0;
            
            }
            if(angulomedio < -4 && angulomedio > 4 )
            {
                
               newHorizontal = 0f;
              contatempo = Time.deltaTime;
                Debug.Log("nao virou pois o angulo é  "+ angulomedio +" so angulo medio antigo é "+angulomedioantigo + "com a força de" + newHorizontal);
               
                somaDosAngulos = 0;
                contador = 0;
                angulomedio = 0;
                contatempo = 0;
            
            }
     }
   
    void mandacomandos()
    {
    carController.horizontalInput = newHorizontal;
    carController.verticalInput = newVertical;
    carController.currentGear = newGear;
    }
    void acelera()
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
        

       

    
       if(distances[5] > minDistance*1.7 ){
            newVertical = 1f;
           // Debug.Log("acelera"+ distances[5] + " a distancia é 0 que a minima");
        }    // 0 a 1 (ré não implementada ainda)
        else if( distances[5] > minDistance*1.4 ){
            newVertical = 0.75f;
          //  Debug.Log("acelera 0.75"+ distances[5] + " a distancia é maior que a minima");
        }    // 0 a 1 (ré não implementada ainda)
       else if( distances[5] > minDistance*1.2 ){
            newVertical = 0.5f;
            //Debug.Log("acelera 0.5"+ distances[5] + " a distancia é maior que a minima");
        }    // 0 a 1 (ré não implementada ainda)
        else if( distances[5] > minDistance*0.5){
            newVertical = 0.2f;
            //Debug.Log("acelera 0"+ distances[5] + " a distancia muito perto da minima");
        }    // 0 a 1 (ré não implementada ainda)
        
        // Análise dos raios (assumindo ordem: frente-esquerda, frente, frente-direita, 
        // esquerda, direita, trás)
            
                   
            // Obstáculo à frente
            if(speed> 0)
            {
            if (distances[5] < minDistance && distances[5] != 0 && speed > 2 )
            {
                newVertical = -1f; // Frear
                //Debug.Log("freia");
               
            }

            }
        // Ajuste de marcha baseado na velocidade (exemplo simples)
            
            if (speed > 2f) newGear = 2;
            if (speed > 3f) newGear = 3;
            if (speed > 4f) newGear = 4;
            if (speed > 6f) newGear = 5;
            Debug.Log("engrenagem"+ newGear);
    }
}
