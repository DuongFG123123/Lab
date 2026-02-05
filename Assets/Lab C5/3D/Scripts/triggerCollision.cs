using UnityEngine;

public class TriggerCollisionTest : MonoBehaviour
{
    void OnCollisionEnter(Collision col)
    {
        Debug.Log("Collision với: " + col.gameObject.name);
    }

    void OnTriggerEnter(Collider col)
    {
        Debug.Log("Trigger với: " + col.gameObject.name);
    }
}
