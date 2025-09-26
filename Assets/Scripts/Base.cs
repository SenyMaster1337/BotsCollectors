using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Base : MonoBehaviour
{
    [SerializeField] private ResourcesScaner _resourceScaner;
    [SerializeField] private ResourceBaseHandler _resourceBaseHandler;
    [SerializeField] private Unit[] _units;
    [SerializeField] private float _delayBeforeSending;

    public event Action<int> ResourceCountChanged;
    public int ResourcesCount = 0;

    private Coroutine _lifetimeCoroutine;
    private bool _isSpawnerEnabled = true;
    private int _firstResouceIndex = 0;

    private List<Vector3> _resourcesPositions = new List<Vector3>();

    private void OnEnable()
    {
        _resourceScaner.ResourceDetected += AddResourcePosition;
        _resourceBaseHandler.ResourceBaseDetected += AddAvailableResource;
    }

    private void OnDisable()
    {
        _resourceScaner.ResourceDetected -= AddResourcePosition;
        _resourceBaseHandler.ResourceBaseDetected -= AddAvailableResource;
    }

    private void Start()
    {
        StartCubesSpawnCount();
    }

    public void AddAvailableResource(Resource resource)
    {
        ++ResourcesCount;
        ResourceCountChanged?.Invoke(ResourcesCount);
    }

    public void AddResourcePosition(Vector3 resourcePosition)
    {
        if(_resourcesPositions.Contains(resourcePosition) == false)
        _resourcesPositions.Add(resourcePosition);

        for (int i = 0; i < _resourcesPositions.Count; i++)
        {
            Debug.Log($"{i + 1}{_resourcesPositions[i]}");
        }
    }

    public void SendUnitToResource()
    {
        bool _isFoundUnit = false;

        for (int i = 0; i < _units.Length && _isFoundUnit == false; i++)
        {
            if (_units[i].IsIdle)
            {
                Vector3 targetPosition = _resourcesPositions[_firstResouceIndex];
                _units[i].StartRunToPosition(targetPosition);
                _resourcesPositions.RemoveAt(_firstResouceIndex);
                _isFoundUnit = true;
            }
        }
    }

    private void StartCubesSpawnCount()
    {
        if (_lifetimeCoroutine != null)
            StopCoroutine(_lifetimeCoroutine);

        _lifetimeCoroutine = StartCoroutine(CountCubesSpawn());
    }

    private IEnumerator CountCubesSpawn()
    {
        var wait = new WaitForSeconds(_delayBeforeSending);

        while (_isSpawnerEnabled)
        {
            if (_resourcesPositions.Count != 0)
            {
                Debug.Log(_resourcesPositions.Count);
                SendUnitToResource();
            }

            yield return wait;
        }
    }
}
