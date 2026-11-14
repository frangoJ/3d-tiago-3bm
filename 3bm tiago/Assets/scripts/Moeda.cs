using UnityEngine;

public class Moeda : MonoBehaviour
{
    [Header("Animação da Moeda")]
    public float velocidadeGiro = 120f;
    public float amplitudeFlutuacao = 0.15f;
    public float velocidadeFlutuacao = 2.5f;

    private Vector3 posicaoInicial;

    private void Start()
    {
        posicaoInicial = transform.position;
    }

    private void Update()
    {
        // Gira no eixo vertical do mundo (Space.World) para não tombar
        transform.Rotate(Vector3.up * velocidadeGiro * Time.deltaTime, Space.World);

        // Faz ela subir e descer suavemente flutuando
        float novoY = posicaoInicial.y + Mathf.Sin(Time.time * velocidadeFlutuacao) * amplitudeFlutuacao;
        transform.position = new Vector3(transform.position.x, novoY, transform.position.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        RoboController robo = other.GetComponent<RoboController>();
        if (robo != null)
        {
            robo.ColetarMoeda();
            Destroy(gameObject);
        }
    }
}