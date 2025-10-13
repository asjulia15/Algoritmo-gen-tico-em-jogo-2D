using UnityEngine;

public class pid : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public  NewMonoBehaviourScript carController;
    // Referência ao script dos raios
    public  raio rayScript;
    [SerializeField] float[] distances = new float[10];
    // Limites para detecção de obstáculos
    public float minDistance = 2.0f; // Distância mínima para reagir
    float newVertical;
    int newGear = 1;
   [SerializeField] float somaDosAngulos = 0f;
   [SerializeField] float somaDasDistancias = 0f;
   [SerializeField] float angulomedio;
   [SerializeField] float angulomedioantigo;
   [SerializeField] float tempoacao;
   [SerializeField] float contatempo;
    [SerializeField] float saindapidcalculad;
     float newHorizontal ; // -1 a 1
    float tempoparaexecutar = 0;

    [SerializeField]float kp;
   [SerializeField] float ki;
   [SerializeField] float kd;
   [SerializeField] float erroantigo;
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
            somaDosAngulos += angulo * distances[i]*distances[i]*distances[i]*distances[i];
            somaDasDistancias += distances[i]*distances[i]*distances[i]*distances[i];
            
            }
            if(somaDasDistancias>0)
            {
            angulomedio = -somaDosAngulos / somaDasDistancias;
            }
       
            
            //Debug.Log("a soma dos angulos é "+somaDosAngulos + " o contador é "+ contador + "angulomeido é "+ angulomedio);
            
            
         
     }
     float integralgiro;
     void gira()
     {

        float giroatual = transform.eulerAngles.z;
        
        float angulodesejado = giroatual+angulomedio;
        angulodesejado=(angulodesejado%360+360)%360;
        
         Debug.Log("angulodesejado"+angulodesejado+"angulomedioantigo"+angulomedio);

        float errogiro = angulodesejado-giroatual;
        if (errogiro > 180) errogiro -= 360;
        if (errogiro < -180) errogiro += 360;
        integralgiro += errogiro*Time.fixedDeltaTime;
        float derivadagiro = (errogiro-erroantigo)/Time.fixedDeltaTime;
        newHorizontal = (kp*errogiro + ki*integralgiro + kd*derivadagiro);
        saindapidcalculad= newHorizontal;
        Debug.Log("saida pid calculada"+newHorizontal);
        if(newHorizontal>1) 
     {
        newHorizontal = 1;
     }   
     if(newHorizontal<-1)
     {
        newHorizontal = -1;
     }
        //newHorizontal = Mathf.Clamp(newHorizontal, 1f, -1f);  
        Debug.Log("saida pid real"+newHorizontal);

       
                
               
                contatempo = 0;
              erroantigo =  errogiro;
       Debug.Log($"Direção: angulodesejado={angulodesejado}, giroatual={giroatual},erroatual={errogiro},erroanterior={erroantigo},vira={newHorizontal}  ");
       Debug.Log(" soma das distancias é "+ somaDasDistancias + "somadosangulos é" + somaDosAngulos);
            Debug.Log("angulo medio é "+ angulomedio);
            angulomedio = 0;
             somaDasDistancias = 0;
        somaDosAngulos = 0;
       
        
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
           // Debug.Log("engrenagem"+ newGear);
    }


}
