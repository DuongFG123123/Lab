using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 2f;          // Tốc độ di chuyển
    public Transform target;          // Mục tiêu (Turret)

    void Update()
    {
        if (target == null) return;

        // Vector hướng từ Enemy tới Turret
        Vector3 direction = (target.position - transform.position).normalized;

        // Di chuyển theo hướng đó
        transform.position += direction * speed * Time.deltaTime;
    }
}
