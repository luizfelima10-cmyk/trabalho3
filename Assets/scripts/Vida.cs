using UnityEngine;

public class Vida : MonoBehaviour
{
    [Header("Configurações de Vida")]
    public int vidaMaxima = 100;
    public int vidaAtual;

    void Start()
    {
        // Começa o jogo com a vida cheia
        vidaAtual = vidaMaxima;
    }

    // Função para receber dano
    public void TomarDano(int quantidadeDano)
    {
        vidaAtual -= quantidadeDano;

        // Garante que a vida não fique menor que 0
        vidaAtual = Mathf.Clamp(vidaAtual, 0, vidaMaxima);

        Debug.Log("Vida atual do jogador: " + vidaAtual);

        if (vidaAtual <= 0)
        {
            Morrer();
        }
    }

    // Função para recuperar vida (Cura)
    public void Curar(int quantidadeCura)
    {
        vidaAtual += quantidadeCura;
        
        // Garante que a vida não passe do máximo
        vidaAtual = Mathf.Clamp(vidaAtual, 0, vidaMaxima);
        
        Debug.Log("Jogador curado! Vida atual: " + vidaAtual);
    }

    // O que acontece quando a vida chega a 0
    void Morrer()
    {
        Debug.Log("O jogador morreu!");
        // Aqui você pode colocar uma animação de morte, reiniciar a fase, etc.
        // Exemplo: Destroy(gameObject); (Destrói o jogador)
    }
}