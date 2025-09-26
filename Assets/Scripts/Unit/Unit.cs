using System.Collections;
using UnityEngine;

public class Unit : MonoBehaviour
{
    [SerializeField] private UnitSpawnPoint _spawnPoint;
    [SerializeField] private AnimatorParameters _animatorParameters;
    [SerializeField] private Transform _transformRenderer;
    [SerializeField] private TargetFlipper _flipper;
    [SerializeField] private UnitMover _mover;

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
        _animatorParameters.PlayRun();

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
            _mover.MoveToPosition(_targetPosition);
            _flipper.Flip(_transformRenderer, _targetPosition);
        }
        else
        {
            _mover.MoveToPosition(_spawnPoint.transform.position);
            _flipper.Flip(_transformRenderer, _spawnPoint.transform.position);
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
            _animatorParameters.StopRun();
        }
    }
}
