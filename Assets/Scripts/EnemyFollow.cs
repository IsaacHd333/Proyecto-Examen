using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public Transform player;
    public float speed = 3f;

    void Update()
    {
        if(player != null)
        {
            Vector3 direction = player.position - transform.position;
            direction.y = 0;

            transform.position += direction.normalized * speed * Time.deltaTime;
        }
    }
}