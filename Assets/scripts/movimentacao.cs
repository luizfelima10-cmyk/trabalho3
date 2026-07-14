using UnityEngine;
using UnityEngine.InputSystem; 

public class movimentacao : MonoBehaviour
{
    private float horizontalinput;
    private Rigidbody2D rb; 
    private bool podePular = true; 

    [SerializeField] private int velocidade = 5;
    [SerializeField] private float forcaDoPulo = 12f; 

    private void Awake() 
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update() 
    {
        if (Keyboard.current != null)
        {
            // Movimentação Horizontal
            horizontalinput = 0f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                horizontalinput = 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                horizontalinput = -1f;

            // Mecânica de Pulo (Barra de Espaço)
            if ((Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame) && podePular)
            {
                // Aplica a velocidade do pulo diretamente no eixo Y
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, forcaDoPulo);
                podePular = false; 
            }
        }
    }

    private void FixedUpdate()
    {
        // Aplica a velocidade horizontal mantendo a velocidade vertical da gravidade/pulo
        rb.linearVelocity = new Vector2(horizontalinput * velocidade, rb.linearVelocity.y);
    }

    private void OnCollisionStay2D(Collision2D colisao)
    {
        // Garante que o pulo é liberado quando estiver tocando no chão
        podePular = true; 
    }

    private void OnCollisionExit2D(Collision2D colisao)
    {
        podePular = false;
    }
}