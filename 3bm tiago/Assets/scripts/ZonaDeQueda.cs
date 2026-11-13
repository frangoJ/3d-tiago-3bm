using UnityEngine;

public class ZonaDeQueda : MonoBehaviour
{
    private bool roundEncerrado = false;

    private void OnTriggerEnter(Collider other)
    {
        if (roundEncerrado) return;

        RoboController robo = other.GetComponent<RoboController>();
        if (robo != null)
        {
            roundEncerrado = true;
            GameManager.Instance.RegistrarQueda(robo.playerID);
        }
    }
}