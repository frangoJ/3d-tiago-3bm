using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class RoboController : MonoBehaviour
{
    [Header("Identificação")]
    public int playerID = 1; // 1 ou 2
    public RoboData dadosRobo;

    private Rigidbody rb;
    private ControlesRobos inputActions;
    private Vector2 inputMovimento;
    private Animator anim;

    private float bonusVelocidade = 0f;
    private float bonusForca = 0f;
    private int moedasColetadas = 0;

    private float timerRecarga;
    private float tempoAtordoado = 0f;
    public bool PodeEmpurrar => dadosRobo != null && timerRecarga >= dadosRobo.tempoRecarga;

    // Padrão Observer (Eventos para a GUI)
    public static event Action<int, float> OnCooldownAtualizado;
    public static event Action<int, int> OnMoedasAtualizadas;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
        inputActions = new ControlesRobos();
    }

    private void Start()
    {
        bool usarCorSecundaria = false;

        if (GameManager.Instance != null)
        {
            dadosRobo = (playerID == 1) ? GameManager.Instance.roboPlayer1 : GameManager.Instance.roboPlayer2;
            usarCorSecundaria = (playerID == 2 && GameManager.Instance.player2UsaCorSecundaria);
        }

        AplicarAtributosIniciais(usarCorSecundaria);
        ConfigurarInputs();
    }

    private void AplicarAtributosIniciais(bool usarCorSecundaria)
    {
        if (dadosRobo == null) return;

        transform.localScale = Vector3.one * dadosRobo.escalaTamanho;
        timerRecarga = dadosRobo.tempoRecarga;
        moedasColetadas = 0;

        OnCooldownAtualizado?.Invoke(playerID, 1f);
        OnMoedasAtualizadas?.Invoke(playerID, moedasColetadas);

        Material matEscolhido = usarCorSecundaria ? dadosRobo.materialSecundario : dadosRobo.materialPrimario;
        if (matEscolhido != null)
        {
            Renderer[] todasAsMalhas = GetComponentsInChildren<Renderer>(true);
            foreach (Renderer malha in todasAsMalhas)
            {
                malha.material = matEscolhido;
            }
        }
    }

    private void ConfigurarInputs()
    {
        if (playerID == 1)
        {
            inputActions.Player1.Enable();
            inputActions.Player1.Move.performed += ctx => inputMovimento = ctx.ReadValue<Vector2>();
            inputActions.Player1.Move.canceled += ctx => inputMovimento = Vector2.zero;
            inputActions.Player1.Empurrar.performed += ctx => TentarEmpurrar();
        }
        else
        {
            inputActions.Player2.Enable();
            inputActions.Player2.Move.performed += ctx => inputMovimento = ctx.ReadValue<Vector2>();
            inputActions.Player2.Move.canceled += ctx => inputMovimento = Vector2.zero;
            inputActions.Player2.Empurrar.performed += ctx => TentarEmpurrar();
        }
    }

    private void OnDestroy()
    {
        if (inputActions != null) inputActions.Dispose();
    }

    private void Update()
    {
        if (tempoAtordoado > 0f)
        {
            tempoAtordoado -= Time.deltaTime;
        }

        if (dadosRobo != null && timerRecarga < dadosRobo.tempoRecarga)
        {
            timerRecarga += Time.deltaTime;
            float progresso = Mathf.Clamp01(timerRecarga / dadosRobo.tempoRecarga);
            OnCooldownAtualizado?.Invoke(playerID, progresso);
        }
    }

    private void FixedUpdate()
    {
        rb.angularVelocity = Vector3.zero;

        if (dadosRobo != null && tempoAtordoado <= 0f)
        {
            MoverRobo();
        }
    }

    private void MoverRobo()
    {
        Vector3 direcao = new Vector3(inputMovimento.x, 0f, inputMovimento.y).normalized;

        if (direcao.magnitude >= 0.1f)
        {
            Quaternion rotacaoAlvo = Quaternion.LookRotation(direcao);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacaoAlvo, 15f * Time.fixedDeltaTime);

            float velAtual = dadosRobo.velocidadeBase + bonusVelocidade;
            Vector3 movimento = direcao * velAtual;
            rb.linearVelocity = new Vector3(movimento.x, rb.linearVelocity.y, movimento.z);

            if (anim != null) anim.SetBool("EstaCorrendo", true);
        }
        else
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x * 0.9f, rb.linearVelocity.y, rb.linearVelocity.z * 0.9f);

            if (anim != null) anim.SetBool("EstaCorrendo", false);
        }
    }

    private void TentarEmpurrar()
    {
        if (!PodeEmpurrar) return;

        timerRecarga = 0f;
        OnCooldownAtualizado?.Invoke(playerID, 0f);

        if (anim != null) anim.SetTrigger("Empurrar");

        Collider[] atingidos = Physics.OverlapSphere(transform.position, dadosRobo.raioAlcanceEmpurrao);

        foreach (Collider col in atingidos)
        {
            if (col.gameObject == gameObject) continue;

            RoboController inimigo = col.GetComponentInParent<RoboController>();
            if (inimigo != null && inimigo != this)
            {
                AplicarForcaNoInimigo(inimigo);
            }
        }
    }

    private void AplicarForcaNoInimigo(RoboController inimigo)
    {
        float distancia = Vector3.Distance(transform.position, inimigo.transform.position);
        float fatorProximidade = Mathf.Clamp01(1f - (distancia / dadosRobo.raioAlcanceEmpurrao)) + 0.5f;
        float forcaTotal = (dadosRobo.forcaEmpurraoBase + bonusForca) * fatorProximidade;

        Vector3 direcaoFrente = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
        Vector3 direcaoArco = (direcaoFrente + Vector3.up * 0.35f).normalized;

        inimigo.tempoAtordoado = 0.4f;

        Rigidbody rbInimigo = inimigo.GetComponent<Rigidbody>();
        if (rbInimigo != null)
        {
            rbInimigo.linearVelocity = Vector3.zero;
            rbInimigo.AddForce(direcaoArco * forcaTotal, ForceMode.Impulse);
        }
    }

    public void ColetarMoeda()
    {
        moedasColetadas++;
        bonusVelocidade += 0.8f;
        bonusForca += 2.5f;

        OnMoedasAtualizadas?.Invoke(playerID, moedasColetadas);
    }
}