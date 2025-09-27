using System.Collections;
using UnityEngine;

public class Unit : MonoBehaviour
{
    [SerializeField] private UnitSpawnPoint _spawnPoint;
    [SerializeField] private AnimatorParameters _animatorParameters;
    [SerializeField] private Transform _transformRenderer;
    [SerializeField] private TargetFlipper _flipper;
    [SerializeField] private UnitMover _mover;
    [SerializeField] private ResourcePicker _resourcePicker;

    private Coroutine _lifetimeCoroutine;
    private Resource _resourceTarget;

    public bool IsIdle { get; private set; }

    private void Awake()
    {
        IsIdle = true;
    }

    public void StartMission(Resource resourceTarget)
    {
        _resourceTarget = resourceTarget;

        if (_lifetimeCoroutine != null)
            StopCoroutine(_lifetimeCoroutine);

        _lifetimeCoroutine = StartCoroutine(PerformMission());
    }

    private IEnumerator PerformMission()
    {
        yield return RunToResource();

        yield return RunToBase();
    }

    public IEnumerator RunToResource()
    {
        IsIdle = false;

        yield return _flipper.Flip(_transformRenderer, _resourceTarget.transform.position);

        _animatorParameters.PlayRun();

        yield return _mover.MoveToPosition(_resourceTarget.transform.position);

        _resourcePicker.PickUp(_resourceTarget);
    }

    public IEnumerator RunToBase()
    {
        yield return _flipper.Flip(_transformRenderer, _spawnPoint.transform.position);

        yield return _mover.MoveToPosition(_spawnPoint.transform.position);

        _resourceTarget.Throw();

        _animatorParameters.StopRun();

        IsIdle = true;
    }
}
