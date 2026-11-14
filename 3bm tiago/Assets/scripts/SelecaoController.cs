using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SelecaoController : MonoBehaviour
{
    [Header("Textos e Botões")]
    public TextMeshProUGUI textoStatus;
    public Button botaoPlay;
    public Button[] botoesRobos; // Arraste os 5 botões aqui na ordem (0 a 4)

    private int indiceP1 = -1;
    private int indiceP2 = -1;

    private void Start()
    {
        if (textoStatus != null)
            textoStatus.text = "Player 1: Escolha seu Robô!";

        // Deixa o botão Play desativado até os dois escolherem
        if (botaoPlay != null)
            botaoPlay.interactable = false;
    }

    public void SelecionarRobo(int indiceRobo)
    {
        if (indiceP1 == -1)
        {
            indiceP1 = indiceRobo;
            MarcarBotao(indiceRobo, "P1 ESCOLHEU");

            if (textoStatus != null)
                textoStatus.text = "Player 2: Escolha seu Robô!";
        }
        else if (indiceP2 == -1)
        {
            indiceP2 = indiceRobo;
            MarcarBotao(indiceRobo, indiceP1 == indiceP2 ? "P1 & P2" : "P2 ESCOLHEU");

            if (textoStatus != null)
                textoStatus.text = "Tudo pronto! Aperte PLAY!";

            // Libera o botão Play
            if (botaoPlay != null)
                botaoPlay.interactable = true;
        }
    }

    private void MarcarBotao(int indice, string textoMarcacao)
    {
        if (botoesRobos != null && indice >= 0 && indice < botoesRobos.Length && botoesRobos[indice] != null)
        {
            TextMeshProUGUI textoBtn = botoesRobos[indice].GetComponentInChildren<TextMeshProUGUI>();
            if (textoBtn != null)
                textoBtn.text = textoMarcacao;
        }
    }

    // Ligue o seu botão PLAY neste método!
    public void IniciarPartida()
    {
        if (indiceP1 != -1 && indiceP2 != -1 && GameManager.Instance != null)
        {
            GameManager.Instance.DefinirEscolhas(indiceP1, indiceP2);
        }
    }
}