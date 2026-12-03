using UnityEngine;

public class CameraSegue : MonoBehaviour
{
    public Transform alvo;
    public float suavidade = 8f;

    void Start()
    {
        if (alvo == null)
        {
            GameObject jogador = GameObject.FindWithTag("Player");

            if (jogador != null)
            {
                alvo = jogador.transform;
            }
        }
    }

    void LateUpdate()
    {
        if (alvo == null) return;

        Vector3 destino = new Vector3(alvo.position.x, alvo.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, destino, suavidade * Time.deltaTime);
    }
}