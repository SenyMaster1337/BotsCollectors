using UnityEngine;

public class TargetFlipper : MonoBehaviour
{
    public void Flip(Transform transform, Vector3 position)
    {
        transform.LookAt(position);
    }
}
