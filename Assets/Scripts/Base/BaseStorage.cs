using System;
using System.Collections.Generic;
using UnityEngine;

public class BaseStorage : MonoBehaviour
{
    private List<Resource> _resources = new List<Resource>();

    public event Action<int> ResourceCountChanged;

    public void AddAvailableResource(Resource resource)
    {
        _resources.Add(resource);
        ResourceCountChanged?.Invoke(_resources.Count);
    }
}
