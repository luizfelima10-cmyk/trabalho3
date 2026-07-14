using UnityEngine;
// Linha obrigatória adicionada para gerenciar as cenas corretamente
using UnityEngine.SceneManagement; 

public class GameManager : MonoBehaviour
{
    // Exemplo de como deve ficar onde você checa ou carrega cenas
    public void ReiniciarFase()
    {
        // ATUALIZADO: Substitui o antigo Application.loadedLevel
        int cenaAtual = SceneManager.GetActiveScene().buildIndex; 
        
        // ATUALIZADO: Substitui o antigo Application.LoadLevel(int)
        SceneManager.LoadScene(cenaAtual); 
    }
}
