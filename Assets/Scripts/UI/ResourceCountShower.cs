using UnityEngine;

public class ResourceCountShower : MonoBehaviour
{
    [SerializeField] private Base _base;
    [SerializeField] private ResourceCountText _resourceCountText;

    private void OnEnable()
    {
        _base.ResourceCountChanged += _resourceCountText.ChangeValue;
    }

    private void OnDisable()
    {
        _base.ResourceCountChanged -= _resourceCountText.ChangeValue;
    }
}
