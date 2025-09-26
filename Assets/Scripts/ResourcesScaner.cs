using System;
using UnityEngine;

public class ResourcesScaner : CollisionHanlder
{
    public event Action<Vector3> ResourceDetected;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Resource resource))
        {
            //if (resource.GetComponent<Rigidbody>().isKinematic == false)
            //ResourceDetected?.Invoke(resource.transform.position);

            if (resource.IsBusy == false)
            {
                resource.ToggleSwitchBusy();
                ResourceDetected?.Invoke(resource.transform.position);
            }
        }
    }
}
