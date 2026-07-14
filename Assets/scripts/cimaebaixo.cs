using UnityEngine;

public class PlataformaMovel : MonoBehaviour
{
    [SerializeField] private float velocidade = 2f; 
    [SerializeField] private float distanciaMovimento = 3f; 

    private Vector3 posicaoInicial;
    private int direcao = 1; // 1 para subir, -1 para descer

    void Start()
    {
        posicaoInicial = transform.position;
    }

    void FixedUpdate() // Alterado para FixedUpdate para física estável
    {
        float limiteSuperior = posicaoInicial.y + distanciaMovimento;
        float limiteInferior = posicaoInicial.y - distanciaMovimento;

        // Movimenta de forma contínua e suave na vertical
        transform.position += Vector3.up * direcao * velocidade * Time.fixedDeltaTime;

        // Inverte a direção ao tocar nos limites
        if (transform.position.y >= limiteSuperior && direcao > 0)
        {
            direcao = -1;
        }
        else if (transform.position.y <= limiteInferior && direcao < 0)
        {
            direcao = 1;
        }
    }

    // Faz o jogador grudar na plataforma ao pisar nela
    private void OnCollisionEnter2D(Collision2D colisao)
    {
        if (colisao.gameObject.CompareTag("Player"))
        {
            colisao.transform.SetParent(transform);
        }
    }

    // Faz o jogador desgrudar ao pular
    private void OnCollisionExit2D(Collision2D colisao)
    {
        if (colisao.gameObject.CompareTag("Player"))
        {
            colisao.transform.SetParent(null);
        }
    }
}
