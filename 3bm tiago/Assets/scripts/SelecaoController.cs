using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SelecaoController : MonoBehaviour
{
    public TextMeshProUGUI textoRoboP1;
    public TextMeshProUGUI textoRoboP2;
    public Button botaoIniciar;

    private int indexP1 = 0;
    private int indexP2 = 0;
    private bool p1Confirmado = false;
    private bool p2Confirmado = false;

    private void Start()
    {
        AtualizarUI();
    }

    public void MudarRoboP1(int direcao)
    {
        if (p1Confirmado) return;
        int total = GameManager.Instance.todosOsRobos.Length;
        indexP1 = (indexP1 + direcao + total) % total;
        AtualizarUI();
    }

    public void MudarRoboP2(int direcao)
    {
        if (p2Confirmado) return;
        int total = GameManager.Instance.todosOsRobos.Length;
        indexP2 = (indexP2 + direcao + total) % total;
        AtualizarUI();
    }

    public void ConfirmarP1() { p1Confirmado = true; VerificarInicio(); }
    public void ConfirmarP2() { p2Confirmado = true; VerificarInicio(); }

    private void AtualizarUI()
    {
        textoRoboP1.text = GameManager.Instance.todosOsRobos[indexP1].nomeRobo;
        textoRoboP2.text = GameManager.Instance.todosOsRobos[indexP2].nomeRobo;
    }

    private void VerificarInicio()
    {
        if (p1Confirmado && p2Confirmado)
        {
            RoboData r1 = GameManager.Instance.todosOsRobos[indexP1];
            RoboData r2 = GameManager.Instance.todosOsRobos[indexP2];
            GameManager.Instance.IniciarPartida(r1, r2);
        }
    }
}