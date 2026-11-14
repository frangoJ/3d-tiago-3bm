using UnityEngine;

public class CameraSeguidora : MonoBehaviour
{
    [Header("Configurações")]
    public int playerIDAlvo = 1; // 1 para P1, 2 para P2
    public Vector3 offset = new Vector3(0f, 8f, -9f); // Distância e altura da câmera
    public float suavizacao = 10f;

    private Transform alvo;

    private void LateUpdate()
    {
        // Procura o robô correspondente caso ainda não tenha encontrado
        if (alvo == null)
        {
            EncontrarRobo();
            return;
        }

        // Calcula a posição desejada atrás/acima do robô e move suavemente
        Vector3 posicaoDesejada = alvo.position + offset;
        transform.position = Vector3.Lerp(transform.position, posicaoDesejada, suavizacao * Time.deltaTime);
        
        // Mantém a câmera olhando para o robô (um pouquinho acima dos pés)
        transform.LookAt(alvo.position + Vector3.up * 1.2f);
    }

    private void EncontrarRobo()
    {
        RoboController[] robos = FindObjectsByType<RoboController>(FindObjectsSortMode.None);
        foreach (RoboController robo in robos)
        {
            if (robo.playerID == playerIDAlvo)
            {
                alvo = robo.transform;
                break;
            }
        }
    }
}