using UnityEngine;

[CreateAssetMenu(fileName = "NovoRobo", menuName = "GuerraDeRobos/RoboData")]
public class RoboData : ScriptableObject
{
    public string nomeRobo;
    public GameObject modeloPrefab; // Visual do robô (opcional, ou use materiais)
    
    [Header("Cores")]
    public Material materialPrimario;
    public Material materialSecundario;

    [Header("Atributos Balanceados")]
    public float escalaTamanho = 1f;
    public float velocidadeBase = 8f;
    public float forcaEmpurraoBase = 15f;
    public float raioAlcanceEmpurrao = 3.5f;
    public float tempoRecarga = 3f;
}