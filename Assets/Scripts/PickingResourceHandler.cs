using System;
using UnityEngine;

public class PickingResourceHandler : CollisionHanlder
{
    public event Action<Resource> ResourceDetected;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Resource pickingObject))
        {
            Debug.Log("Руда в ногах");
            ResourceDetected?.Invoke(pickingObject);
        }
    }
}
