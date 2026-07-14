using UnityEngine;

public class Porta : MonoBehaviour
{
    void Update()
    {
        if (chaves.chave == 5)
        {
            Destroy(gameObject);
            Debug.Log("porta abril");
        }




    }
}
