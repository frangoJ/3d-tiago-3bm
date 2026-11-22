using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SelecaoController : MonoBehaviour
{
    [Header("Textos e Botões")]
    public TextMeshProUGUI textoStatus;
    public Button botaoPlay;
    public Button[] botoesRobos; // Arraste os 5 botões aqui na ordem dos índices (0 a 4)

    private int indiceP1 = -1;
    private int indiceP2 = -1;

    private void Start()
    {
        AtualizarNomesBotoes();

        if (textoStatus != null)
            textoStatus.text = "Player 1: Escolha seu Robô!";

        if (botaoPlay != null)
            botaoPlay.interactable = false;
    }

    private void AtualizarNomesBotoes()
    {
        if (botoesRobos == null || GameManager.Instance == null || GameManager.Instance.todosOsRobos == null)
            return;

        for (int i = 0; i < botoesRobos.Length; i++)
        {
            if (botoesRobos[i] != null && i < GameManager.Instance.todosOsRobos.Length && GameManager.Instance.todosOsRobos[i] != null)
            {
                TextMeshProUGUI textoBtn = botoesRobos[i].GetComponentInChildren<TextMeshProUGUI>();
                if (textoBtn != null)
                {
                    textoBtn.text = GameManager.Instance.todosOsRobos[i].nomeRobo;
                }
            }
        }
    }

    public void SelecionarRobo(int indiceRobo)
    {
        if (indiceP1 == -1)
        {
            indiceP1 = indiceRobo;
            AtualizarMarcacoes();

            if (textoStatus != null)
                textoStatus.text = "Player 2: Escolha seu Robô!";
        }
        else if (indiceP2 == -1)
        {
            indiceP2 = indiceRobo;
            AtualizarMarcacoes();

            if (textoStatus != null)
                textoStatus.text = "Tudo pronto! Aperte PLAY!";

            if (botaoPlay != null)
                botaoPlay.interactable = true;
        }
    }

    private void AtualizarMarcacoes()
    {
        if (botoesRobos == null) return;

        for (int i = 0; i < botoesRobos.Length; i++)
        {
            if (botoesRobos[i] == null) continue;

            TextMeshProUGUI textoBtn = botoesRobos[i].GetComponentInChildren<TextMeshProUGUI>();
            if (textoBtn == null) continue;

            string nomeBase = (GameManager.Instance != null && i < GameManager.Instance.todosOsRobos.Length && GameManager.Instance.todosOsRobos[i] != null)
                ? GameManager.Instance.todosOsRobos[i].nomeRobo
                : "Robô " + i;

            if (i == indiceP1 && i == indiceP2)
                textoBtn.text = nomeBase + "\n(P1 & P2)";
            else if (i == indiceP1)
                textoBtn.text = nomeBase + "\n(P1)";
            else if (i == indiceP2)
                textoBtn.text = nomeBase + "\n(P2)";
            else
                textoBtn.text = nomeBase;
        }
    }

    // Opcional: botão para resetar escolhas caso queiram trocar antes de dar Play
    public void LimparEscolhas()
    {
        indiceP1 = -1;
        indiceP2 = -1;
        AtualizarNomesBotoes();

        if (textoStatus != null)
            textoStatus.text = "Player 1: Escolha seu Robô!";

        if (botaoPlay != null)
            botaoPlay.interactable = false;
    }

    public void IniciarPartida()
    {
        if (indiceP1 != -1 && indiceP2 != -1 && GameManager.Instance != null)
        {
            GameManager.Instance.DefinirEscolhas(indiceP1, indiceP2);
        }
    }
}