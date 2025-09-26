using System;
using UnityEngine;

public class PickingResourceHandler : CollisionHanlder
{
    public event Action<Resource> ResourceFounded;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Resource resource))
        {
            ResourceFounded?.Invoke(resource);
        }
    }
}
