using UnityEngine;

public class recompensacheckpoint : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
[SerializeField] private NewMonoBehaviourScript carController;
    public float pontospositivos; 



    private Transform checkManager; // CheckManager encontrado pela tag
    private Transform[] checkpoints;
    public int currentCheckpoint = 0;

    private Vector2 lastPos;

    void Start()
    {
        // Pega o CheckManager pela tag "CheckManager"
        GameObject managerObj = GameObject.FindGameObjectWithTag("CheckManager");
        if (managerObj == null)
        {
            Debug.LogError("Nenhum GameObject com tag 'CheckManager' encontrado!");
            return;
        }

        checkManager = managerObj.transform;

        // Pega todos os checkpoints filhos do CheckManager
        int count = checkManager.childCount;
        checkpoints = new Transform[count];
        for (int i = 0; i < count; i++)
        {
            checkpoints[i] = checkManager.GetChild(i);
        }

        // Inicializa a posição anterior
        lastPos = transform.position;
    }

    void Update()
    {
        if (checkpoints == null || checkpoints.Length == 0) return;

        CheckCheckpointCrossing();
        lastPos = transform.position; // Atualiza posição após checagem
    }

    void CheckCheckpointCrossing()
    {
        Transform cp = checkpoints[currentCheckpoint];

        // Pega os dois filhos do checkpoint (esquerdo e direito)
        Vector2 a = cp.GetChild(0).position;
        Vector2 b = cp.GetChild(1).position;

        Vector2 p1 = lastPos;
        Vector2 p2 = transform.position;

        if (LinesIntersect(a, b, p1, p2))
        {
            currentCheckpoint = (currentCheckpoint + 1) % checkpoints.Length;
            Debug.Log("Checkpoint " + currentCheckpoint + " alcançado!");
            pontospositivos += 2*carController.speed*5; // Subtrai 1 ponto
        }
    }

    bool LinesIntersect(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        float det = (b.x - a.x) * (d.y - c.y) - (b.y - a.y) * (d.x - c.x);
        if (det == 0) return false;

        float t = ((c.x - a.x) * (d.y - c.y) - (c.y - a.y) * (d.x - c.x)) / det;
        float u = ((c.x - a.x) * (b.y - a.y) - (c.y - a.y) * (b.x - a.x)) / det;

        return (t >= 0 && t <= 1 && u >= 0 && u <= 1);
    }
}




    

