using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;

    private Coroutine _lifetimeCoroutine;
    private bool _isSpawnerEnabled = true;

    public bool IsIdle { get; private set; }

    Vector3 _resourcePosition;

    private void Awake()
    {
        IsIdle = true;
    }

    public void StartCubesSpawnCount(Vector3 resourcePosition)
    {
        _resourcePosition = resourcePosition;

        if (_lifetimeCoroutine != null)
            StopCoroutine(_lifetimeCoroutine);

        _lifetimeCoroutine = StartCoroutine(CountCubesSpawn());
    }

    private IEnumerator CountCubesSpawn()
    {
        var wait = new WaitForSeconds(0.02f);

        while (_isSpawnerEnabled)
        {
            yield return wait;
            RunToResource();
        }
    }

    public void RunToResource()
    {
        IsIdle = false;
        transform.position = Vector3.MoveTowards(transform.position, _resourcePosition, _moveSpeed * Time.deltaTime);
        transform.LookAt(_resourcePosition);
    }
}
