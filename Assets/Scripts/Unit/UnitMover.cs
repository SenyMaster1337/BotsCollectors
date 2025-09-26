using UnityEngine;

public class UnitMover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 8;

    public void MoveToPosition(Vector3 targetPosition)
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, _moveSpeed * Time.deltaTime);
    }
}
