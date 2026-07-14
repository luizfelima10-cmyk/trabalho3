using UnityEngine;

public class MovimentoPatrulha : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    public float velocidade = 2f;    // Velocidade do bloco
    public float distancia = 5f;     // Distância máxima que ele vai percorrer

    [Header("Direção")]
    public bool moverNaHorizontal = true; // Se marcado vai pros lados. Se desmarcado vai pra cima/baixo.

    private Vector2 posicaoInicial;

    void Start()
    {
        // Salva a posição onde o bloco começou no mapa
        posicaoInicial = transform.position;
    }

    void Update()
    {
        // O PingPong calcula o vai e vem baseado no tempo do jogo
        float deslocamento = Mathf.PingPong(Time.time * velocidade, distancia);

        if (moverNaHorizontal)
        {
            // Move no eixo X (Frente e Trás)
            transform.position = new Vector2(posicaoInicial.x + deslocamento, posicaoInicial.y);
        }
        else
        {
            // Move no eixo Y (Cima e Baixo)
            transform.position = new Vector2(posicaoInicial.x, posicaoInicial.y + deslocamento);
        }
    }
}
