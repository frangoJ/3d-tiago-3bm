using UnityEngine;
using UnityEngine.UI;
using TMPro; // Use TextMeshPro para textos

public class GUIController : MonoBehaviour
{
    [Header("Barras de Cooldown (Image Type = Filled)")]
    public Image barraCooldownP1;
    public Image barraCooldownP2;

    [Header("Placar de Rounds")]
    public TextMeshProUGUI textoPlacarP1;
    public TextMeshProUGUI textoPlacarP2;

    private void OnEnable()
    {
        // Inscreve-se nos eventos (Observer)
        RoboController.OnCooldownAtualizado += AtualizarBarra;
        GameManager.OnPlacarAtualizado += AtualizarPlacar;
    }

    private void OnDisable()
    {
        // Cancela inscrição para evitar erros de memória
        RoboController.OnCooldownAtualizado -= AtualizarBarra;
        GameManager.OnPlacarAtualizado -= AtualizarPlacar;
    }

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            AtualizarPlacar(GameManager.Instance.roundsPlayer1, GameManager.Instance.roundsPlayer2);
        }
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
        if (textoPlacarP1 != null) textoPlacarP1.text = $"P1: {p1}";
        if (textoPlacarP2 != null) textoPlacarP2.text = $"P2: {p2}";
    }
}