using UnityEngine;

public class SpawnerMonstros : MonoBehaviour
{
    public GameObject monstroPrefab;
    public float intervalo = 2f;
    public int maximoVivos = 6;

    [Header("Area de spawn (centro = posicao deste objeto)")]
    public Vector2 areaMetade = new Vector2(19f, 11f);
    public float distanciaMinima = 11f;

    private Transform alvoPlayer;
    private float proximoSpawn;

    void Start()
    {
        GameObject jogador = GameObject.FindWithTag("Player");

        if (jogador != null)
        {
            alvoPlayer = jogador.transform;
        }

        proximoSpawn = Time.time + intervalo;
    }

    void Update()
    {
        if (alvoPlayer == null) return;
        if (Time.time < proximoSpawn) return;

        proximoSpawn = Time.time + intervalo;

        if (ContadorOrbes.Instancia != null && ContadorOrbes.Instancia.TudoColetado) return;

        int vivos = GameObject.FindGameObjectsWithTag("Enemy").Length;

        if (vivos >= maximoVivos) return;

        Vector2 posicao = SortearPosicao();

        GameObject novo = Instantiate(monstroPrefab, posicao, Quaternion.identity);
        Inimigo inimigo = novo.GetComponent<Inimigo>();

        if (inimigo != null)
        {
            inimigo.cor = (InkColor)Random.Range(0, 3);
        }
    }

    Vector2 SortearPosicao()
    {
        Vector2 centro = transform.position;
        Vector2 posicao = centro;

        for (int i = 0; i < 10; i++)
        {
            float x = Random.Range(-areaMetade.x, areaMetade.x);
            float y = Random.Range(-areaMetade.y, areaMetade.y);
            posicao = centro + new Vector2(x, y);

            if (Vector2.Distance(posicao, alvoPlayer.position) >= distanciaMinima)
            {
                return posicao;
            }
        }

        return posicao;
    }
}