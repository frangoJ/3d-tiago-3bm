using UnityEngine;

public class SpawnerRobos : MonoBehaviour
{
    public Transform pontoSpawnP1;
    public Transform pontoSpawnP2;

    // Caso teste direto na cena Gameplay sem passar pelo _Boot
    public RoboData roboTesteP1;
    public RoboData roboTesteP2;

    private void Start()
    {
        RoboData dados1 = (GameManager.Instance != null) ? GameManager.Instance.roboPlayer1 : roboTesteP1;
        RoboData dados2 = (GameManager.Instance != null) ? GameManager.Instance.roboPlayer2 : roboTesteP2;

        InstanciarRobo(dados1, pontoSpawnP1, 1);
        InstanciarRobo(dados2, pontoSpawnP2, 2);
    }

    private void InstanciarRobo(RoboData dados, Transform ponto, int id)
    {
        if (dados == null || dados.modeloPrefab == null) return;

        GameObject roboObj = Instantiate(dados.modeloPrefab, ponto.position, ponto.rotation);
        RoboController controller = roboObj.GetComponent<RoboController>();
        controller.playerID = id;
        controller.dadosRobo = dados;
    }
}