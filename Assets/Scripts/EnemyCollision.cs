using UnityEngine;

public class EnemyCollision : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Jugador tocado"); 
            FindFirstObjectByType<GameManager>().LoseGame();
        }
    }
}