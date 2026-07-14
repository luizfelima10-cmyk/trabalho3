using UnityEngine;
// Linha obrigatória para carregar novas fases
using UnityEngine.SceneManagement; 

public class Portal : MonoBehaviour
{
    // Digite o nome exato da fase que quer carregar no Inspector da Unity
    [SerializeField] private string nomeDaProximaFase; 

    // Detecta quando algo entra na área do portal
    private void OnTriggerEnter2D(Collider2D colisor)
    {
        // Verifica se quem entrou no portal foi o jogador
        if (colisor.CompareTag("Player"))
        {
            AvancarFase();
        }
    }

    private void AvancarFase()
    {
        if (!string.IsNullOrEmpty(nomeDaProximaFase))
        {
            // Carrega a fase pelo nome configurado
            SceneManager.LoadScene(nomeDaProximaFase);
        }
        else
        {
            Debug.LogWarning("O nome da próxima fase não foi definido no Inspector do Portal!");
        }
    }
}
