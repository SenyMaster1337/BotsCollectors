using UnityEngine;

public class ResourcePicker : MonoBehaviour
{
    [SerializeField] private PickingResourceHandler _resourceHandler;

    private Resource _currentObject;

    private void OnEnable()
    {
        _resourceHandler.ResourceFounded += PickUp;
    }

    private void OnDisable()
    {
        _resourceHandler.ResourceFounded -= PickUp;
    }

    public void PickUp(Resource resource)
    {
        _currentObject = resource;
        _currentObject.PickUp(transform);
    }
}
