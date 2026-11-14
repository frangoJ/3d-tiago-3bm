using UnityEngine;

public class ZonaDeQueda : MonoBehaviour
{
    private bool roundFinalizado = false;

    private void OnTriggerEnter(Collider other)
    {
        if (roundFinalizado) return;

        RoboController robo = other.GetComponentInParent<RoboController>();
        if (robo != null)
        {
            roundFinalizado = true;

            // Desativa o robô que caiu para sumir da tela e não disparar de novo
            robo.gameObject.SetActive(false);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegistrarQueda(robo.playerID);
            }
        }
    }
}