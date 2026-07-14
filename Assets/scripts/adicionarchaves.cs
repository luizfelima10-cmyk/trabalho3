using UnityEngine;

public class adicionarchaves : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            chaves.chave += 1;
            Destroy(gameObject);
            Debug.Log(chaves.chave);

        }
    }
}
