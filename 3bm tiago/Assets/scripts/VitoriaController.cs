using UnityEngine;
using TMPro;

public class VitoriaController : MonoBehaviour
{
    public TextMeshProUGUI textoVencedor;

    private void Start()
    {
        if (GameManager.Instance == null) return;

        int vencedor = GameManager.Instance.vencedorPartida;
        string nomeRobo = (vencedor == 1) 
            ? GameManager.Instance.roboPlayer1.nomeRobo 
            : GameManager.Instance.roboPlayer2.nomeRobo;

        textoVencedor.text = $"JOGADOR {vencedor} VENCEU!\nRobô: {nomeRobo}";
    }

    // Conecte este método ao botão "Voltar para Seleção"
    public void BotaoVoltar()
    {
        GameManager.Instance.VoltarParaSelecao();
    }
}