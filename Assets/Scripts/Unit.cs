using System.Collections;
using UnityEngine;

public class Unit : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private SpawnPoint _spawnPoint;

    private Coroutine _lifetimeCoroutine;
    private bool _isSpawnerEnabled = true;
    private Vector3 _targetPosition;
    private float _dealy = 0.02f;

    public bool IsIdle { get; private set; }

    public bool HasUnitReachedToResource { get; private set; }

    private void Awake()
    {
        IsIdle = true;
        HasUnitReachedToResource = false;
    }

    public void StartRunToPosition(Vector3 position)
    {
        _targetPosition = position;
        IsIdle = false;

        if (_lifetimeCoroutine != null)
            StopCoroutine(_lifetimeCoroutine);

        _lifetimeCoroutine = StartCoroutine(RunToPosition());
    }

    private IEnumerator RunToPosition()
    {
        var wait = new WaitForSeconds(_dealy);

        while (_isSpawnerEnabled)
        {
            yield return wait;
            MoveToGivenPosition();
        }
    }

    public void MoveToGivenPosition()
    {
        if (HasUnitReachedToResource == false && _targetPosition != Vector3.zero)
        {
            transform.position = Vector3.MoveTowards(transform.position, _targetPosition, _moveSpeed * Time.deltaTime);
            transform.LookAt(_targetPosition);
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, _spawnPoint.transform.position, _moveSpeed * Time.deltaTime);
            transform.LookAt(_spawnPoint.transform.position);
        }

        if(transform.position == _targetPosition)
        {
            HasUnitReachedToResource = true;
            _targetPosition = Vector3.zero;
        }

        if(transform.position == _spawnPoint.transform.position)
        {
            IsIdle = true;
            HasUnitReachedToResource = false;
        }
    }
}
