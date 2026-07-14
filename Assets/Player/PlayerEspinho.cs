using Unity.VisualScripting;
using UnityEngine;

public class PlayerEspinho : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("espinho1"))
        {
            transform.position = new Vector2(-13.0f,0.8f);


        }
    }




}
