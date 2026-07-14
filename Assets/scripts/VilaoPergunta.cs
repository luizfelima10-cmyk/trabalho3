using UnityEngine;
using TMPro; // Necessário para a interface de texto moderna

public class VilaoPergunta : MonoBehaviour
{
    [Header("Configurações de UI")]
    public GameObject painelPergunta;
    public TMP_InputField campoResposta;

    [Header("Configurações do Portão")]
    public GameObject portaoPedra;
    
    [Header("Configurações do Desafio")]
    public string respostaCorreta = "42"; // Coloque aqui a resposta certa da sua pergunta

    private bool jogadorPerto = false;

    void Update()
    {
        // Se o jogador estiver na área verde e apertar a tecla E, abre a interface
        if (jogadorPerto && Input.GetKeyDown(KeyCode.E))
        {
            if (painelPergunta != null)
            {
                painelPergunta.SetActive(true);
            }
        }
    }

    // Identifica se o jogador entrou na área do collider verde
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jogadorPerto = true;
        }
    }

    // Identifica se o jogador se afastou do vilão
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jogadorPerto = false;
            if (painelPergunta != null)
            {
                painelPergunta.SetActive(false); // Fecha a janela se ele for embora
            }
        }
    }

    // Esta função será ativada quando o botão "Enviar" da interface for clicado
    public void VerificarResposta()
    {
        if (campoResposta != null && campoResposta.text.ToLower() == respostaCorreta.ToLower())
        {
            AbrirPortao();
        }
        else
        {
            Debug.Log("Resposta errada! Tente novamente.");
        }
    }

    void AbrirPortao()
    {
        if (painelPergunta != null) painelPergunta.SetActive(false);
        
        if (portaoPedra != null)
        {
            portaoPedra.SetActive(false); // Faz o blocão sumir do mapa
        }
    }
}