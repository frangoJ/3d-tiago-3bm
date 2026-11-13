using UnityEngine;

public class SpawnerMoedas : MonoBehaviour
{
    public GameObject prefabMoeda;
    public float intervaloSpawn = 4f;
    public Vector2 limiteArenaX = new Vector2(-8f, 8f);
    public Vector2 limiteArenaZ = new Vector2(-8f, 8f);
    public float alturaSpawn = 1f;

    private void Start()
    {
        InvokeRepeating(nameof(GerarMoeda), 2f, intervaloSpawn);
    }

    private void GerarMoeda()
    {
        float x = Random.Range(limiteArenaX.x, limiteArenaX.y);
        float z = Random.Range(limiteArenaZ.x, limiteArenaZ.y);
        Vector3 pos = new Vector3(x, alturaSpawn, z);

        Instantiate(prefabMoeda, pos, Quaternion.identity);
    }
}