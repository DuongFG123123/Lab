using UnityEngine;
using UnityEngine.Events;

public class Publisher : MonoBehaviour
{
    public UnityEvent onEvent;

    public void TriggerEvent()
    {
        Debug.Log("Phát sự kiện");
        onEvent.Invoke();
    }
}
