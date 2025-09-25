using UnityEngine;

public class ResourcePicker : MonoBehaviour
{
    [SerializeField] private PickingResourceHandler _resourceHandler;

    private Resource _currentObject;

    private void OnEnable()
    {
        _resourceHandler.ResourceDetected += PickUp;
    }

    private void OnDisable()
    {
        _resourceHandler.ResourceDetected -= PickUp;
    }

    public void PickUp(Resource resource)
    {
        _currentObject = resource;
        _currentObject.PickUp(transform);
    }
}
