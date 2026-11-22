using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GUIController : MonoBehaviour
{
    [Header("Barras de Cooldown (Image Type = Filled)")]
    public Image barraCooldownP1;
    public Image barraCooldownP2;

    [Header("Placar de Rounds")]
    public TextMeshProUGUI textoPlacarCentral; // Mostra "0 X 0" no centro
    public TextMeshProUGUI textoPlacarP1;      // Opcional: se usar textos separados
    public TextMeshProUGUI textoPlacarP2;      // Opcional: se usar textos separados

    [Header("Contador de Moedas")]
    public TextMeshProUGUI textoMoedasP1;
    public TextMeshProUGUI textoMoedasP2;

    private void OnEnable()
    {
        RoboController.OnCooldownAtualizado += AtualizarBarra;
        RoboController.OnMoedasAtualizadas += AtualizarMoedas;
        GameManager.OnPlacarAtualizado += AtualizarPlacar;
    }

    private void OnDisable()
    {
        RoboController.OnCooldownAtualizado -= AtualizarBarra;
        RoboController.OnMoedasAtualizadas -= AtualizarMoedas;
        GameManager.OnPlacarAtualizado -= AtualizarPlacar;
    }

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            AtualizarPlacar(GameManager.Instance.roundsPlayer1, GameManager.Instance.roundsPlayer2);
        }

        AtualizarMoedas(1, 0);
        AtualizarMoedas(2, 0);
    }

    private void AtualizarBarra(int playerID, float valorNormalizado)
    {
        if (playerID == 1 && barraCooldownP1 != null)
            barraCooldownP1.fillAmount = valorNormalizado;
        else if (playerID == 2 && barraCooldownP2 != null)
            barraCooldownP2.fillAmount = valorNormalizado;
    }

    private void AtualizarPlacar(int p1, int p2)
    {
        if (textoPlacarCentral != null)
            textoPlacarCentral.text = p1 + " X " + p2;

        if (textoPlacarP1 != null)
            textoPlacarP1.text = p1.ToString();

        if (textoPlacarP2 != null)
            textoPlacarP2.text = p2.ToString();
    }

    private void AtualizarMoedas(int playerID, int totalMoedas)
    {
        if (playerID == 1 && textoMoedasP1 != null)
            textoMoedasP1.text = totalMoedas.ToString();
        else if (playerID == 2 && textoMoedasP2 != null)
            textoMoedasP2.text = totalMoedas.ToString();
    }
}