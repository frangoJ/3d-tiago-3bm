using UnityEngine;

public class Moeda : MonoBehaviour
{
    private void Update()
    {
        transform.Rotate(Vector3.up * 90f * Time.deltaTime); // Gira bonito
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