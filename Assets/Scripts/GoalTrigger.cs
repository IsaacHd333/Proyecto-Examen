using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            GameManager gm = FindFirstObjectByType<GameManager>();

            if(gm.CanWin())
            {
                gm.WinGame();
            }
        }
    }
}