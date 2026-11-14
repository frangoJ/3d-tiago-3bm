using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Configurações Gerais")]
    public RoboData[] todosOsRobos; // Arraste os 5 ScriptableObjects aqui no Inspector

    // Dados da Partida Atual
    public RoboData roboPlayer1;
    public RoboData roboPlayer2;
    public bool player2UsaCorSecundaria;

    public int roundsPlayer1 { get; private set; }
    public int roundsPlayer2 { get; private set; }
    public int vencedorPartida { get; private set; } // 1 ou 2

    // Padrão Observer (Eventos para a GUI escutar)
    public static event Action<int, int> OnPlacarAtualizado;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        // Inicia o jogo indo para a seleção (se estiver na cena _Boot)
        if (SceneManager.GetActiveScene().name == "_Boot")
        {
            SceneManager.LoadScene("Menu");
        }
    }
    
    public void DefinirEscolhas(int indiceP1, int indiceP2)
    {
        if (todosOsRobos == null || todosOsRobos.Length == 0) return;

        roboPlayer1 = todosOsRobos[indiceP1];
        roboPlayer2 = todosOsRobos[indiceP2];
        
        // Se os dois jogadores escolherem o mesmo robô, ativa a cor secundária no P2
        player2UsaCorSecundaria = (indiceP1 == indiceP2);

        // Reinicia o placar para a nova partida
        roundsPlayer1 = 0;
        roundsPlayer2 = 0;

        // Carrega a arena e a interface por cima (modo aditivo)
        UnityEngine.SceneManagement.SceneManager.LoadScene("Gameplay");
        UnityEngine.SceneManagement.SceneManager.LoadScene("GUI", UnityEngine.SceneManagement.LoadSceneMode.Additive);
    }

    public void IniciarPartida(RoboData p1, RoboData p2)
    {
        roboPlayer1 = p1;
        roboPlayer2 = p2;
        
        // Se escolheram o mesmo robô, P2 ganha a cor secundária
        player2UsaCorSecundaria = (p1 == p2);

        roundsPlayer1 = 0;
        roundsPlayer2 = 0;

        CarregarCenasDeJogo();
    }

    private void CarregarCenasDeJogo()
    {
        SceneManager.LoadScene("Gameplay");
        // Carrega a GUI por cima da Gameplay (Aditiva)
        SceneManager.LoadScene("GUI", LoadSceneMode.Additive);
    }

    public void RegistrarQueda(int jogadorQueCaiu)
    {
        if (jogadorQueCaiu == 1) roundsPlayer2++;
        else if (jogadorQueCaiu == 2) roundsPlayer1++;

        // Notifica a GUI
        OnPlacarAtualizado?.Invoke(roundsPlayer1, roundsPlayer2);

        // Verifica melhor de 3 (quem fizer 2 pontos ganha)
        if (roundsPlayer1 >= 2)
        {
            vencedorPartida = 1;
            SceneManager.LoadScene("Vitoria");
        }
        else if (roundsPlayer2 >= 2)
        {
            vencedorPartida = 2;
            SceneManager.LoadScene("Vitoria");
        }
        else
        {
            // Reinicia o round
            CarregarCenasDeJogo();
        }
    }

    public void VoltarParaSelecao()
    {
        SceneManager.LoadScene("Selecao");
    }
}