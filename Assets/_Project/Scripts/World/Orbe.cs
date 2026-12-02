using UnityEngine;

public class Orbe : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D outro)
    {
        if (!outro.CompareTag("Player")) return;

        if (ContadorOrbes.Instancia != null)
        {
            ContadorOrbes.Instancia.AdicionarOrbe();
        }

        Destroy(gameObject);
    }
}