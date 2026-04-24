using UnityEngine;

public class Coleccionable : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.GM != null)
            {
                GameManager.GM.SumarPunto();
                Destroy(gameObject);
            }
        }
    }
}