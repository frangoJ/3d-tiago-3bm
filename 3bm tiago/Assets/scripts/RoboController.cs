using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class RoboController : MonoBehaviour
{
    [Header("Identificação")]
    public int playerID = 1; // 1 ou 2
    public RoboData dadosRobo;
    public MeshRenderer malhaVisual; // Para trocar a cor

    private Rigidbody rb;
    private ControlesRobos inputActions;
    private Vector2 inputMovimento;

    // Status dinâmicos (aumentam com moedas)
    private float bonusVelocidade = 0f;
    private float bonusForca = 0f;

    // Controle de Cooldown
    private float timerRecarga;
    public bool PodeEmpurrar => timerRecarga >= dadosRobo.tempoRecarga;

    // Padrão Observer: envia (playerID, porcentagemDaBarra 0 a 1)
    public static event Action<int, float> OnCooldownAtualizado;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        inputActions = new ControlesRobos();
    }

    private void Start()
    {
        // Puxa os dados escolhidos no GameManager (se existir)
        if (GameManager.Instance != null)
        {
            dadosRobo = (playerID == 1) ? GameManager.Instance.roboPlayer1 : GameManager.Instance.roboPlayer2;
            bool usarCorSecundaria = (playerID == 2 && GameManager.Instance.player2UsaCorSecundaria);
            
            if (malhaVisual != null && dadosRobo != null)
            {
                malhaVisual.material = usarCorSecundaria ? dadosRobo.materialSecundario : dadosRobo.materialPrimario;
            }
        }

        AplicarAtributosIniciais();
        ConfigurarInputs();
    }

    private void AplicarAtributosIniciais()
    {
        if (dadosRobo == null) return;
        transform.localScale = Vector3.one * dadosRobo.escalaTamanho;
        timerRecarga = dadosRobo.tempoRecarga; // Começa carregado
        OnCooldownAtualizado?.Invoke(playerID, 1f);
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
        inputActions.Dispose();
    }

    private void Update()
    {
        // Atualiza a barra de cooldown
        if (timerRecarga < dadosRobo.tempoRecarga)
        {
            timerRecarga += Time.deltaTime;
            float progresso = Mathf.Clamp01(timerRecarga / dadosRobo.tempoRecarga);
            OnCooldownAtualizado?.Invoke(playerID, progresso);
        }
    }

    private void FixedUpdate()
    {
        MoverRobo();
    }

    private void MoverRobo()
    {
        Vector3 direcao = new Vector3(inputMovimento.x, 0f, inputMovimento.y).normalized;

        if (direcao.magnitude >= 0.1f)
        {
            // Rotaciona o robô para onde ele está andando
            Quaternion rotacaoAlvo = Quaternion.LookRotation(direcao);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacaoAlvo, 15f * Time.fixedDeltaTime);

            // Move aplicando velocidade mantendo a gravidade (rb.velocity.y)
            float velAtual = dadosRobo.velocidadeBase + bonusVelocidade;
            Vector3 movimento = direcao * velAtual;
            rb.linearVelocity = new Vector3(movimento.x, rb.linearVelocity.y, movimento.z);
        }
        else
        {
            // Freia suavemente no eixo X e Z sem travar o empurrão
            rb.linearVelocity = new Vector3(rb.linearVelocity.x * 0.9f, rb.linearVelocity.y, rb.linearVelocity.z * 0.9f);
        }
    }

    private void TentarEmpurrar()
    {
        if (!PodeEmpurrar) return;

        // Zera o cooldown
        timerRecarga = 0f;
        OnCooldownAtualizado?.Invoke(playerID, 0f);

        // Procura colisores ao redor do robô
        Collider[] atingidos = Physics.OverlapSphere(transform.position, dadosRobo.raioAlcanceEmpurrao);

        foreach (Collider col in atingidos)
        {
            // Ignora a si mesmo
            if (col.gameObject == gameObject) continue;

            RoboController inimigo = col.GetComponent<RoboController>();
            if (inimigo != null)
            {
                AplicarForcaNoInimigo(inimigo);
            }
        }
    }

    private void AplicarForcaNoInimigo(RoboController inimigo)
    {
        float distancia = Vector3.Distance(transform.position, inimigo.transform.position);
        
        // Quanto mais perto (distancia menor), maior o multiplicador (entre 0.5x e 1.5x)
        float fatorProximidade = Mathf.Clamp01(1f - (distancia / dadosRobo.raioAlcanceEmpurrao)) + 0.5f;
        float forcaTotal = (dadosRobo.forcaEmpurraoBase + bonusForca) * fatorProximidade;

        // Direção: para onde ESTE robô está olhando + um impulso para cima (arco)
        Vector3 direcaoArco = (transform.forward + Vector3.up * 0.65f).normalized;

        Rigidbody rbInimigo = inimigo.GetComponent<Rigidbody>();
        rbInimigo.AddForce(direcaoArco * forcaTotal, ForceMode.Impulse);
    }

    public void ColetarMoeda()
    {
        bonusVelocidade += 0.8f;
        bonusForca += 2.5f;
    }
}