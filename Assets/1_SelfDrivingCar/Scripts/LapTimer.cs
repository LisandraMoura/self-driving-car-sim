using UnityEngine;
using System;

public class LapTimer : MonoBehaviour
{
    [Header("Config")]
    public float minLapTime = 30f;

    public float CurrentLapTime { get; private set; }
    public float BestLapTime { get; private set; } = Mathf.Infinity;
    public float LastLapTime { get; private set; }
    public int LapCount { get; private set; }
    public bool IsRaceStarted { get; private set; }
    public bool IsLastLapValid { get; private set; }

    public event Action<float> OnLapCompleted;
    public event Action<float> OnNewBestLap;

    private CheckpointManager _checkpointManager;

    void Start()
    {
        _checkpointManager = FindObjectOfType<CheckpointManager>();
    }

    void Update()
    {
        if (IsRaceStarted)
            CurrentLapTime += Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (!IsRaceStarted)
        {
            IsRaceStarted = true;
            CurrentLapTime = 0f;
            _checkpointManager?.ResetCheckpoints();
            return;
        }

        if (CurrentLapTime < minLapTime) return;

        bool allCheckpoints = _checkpointManager == null || _checkpointManager.AllCheckpointsPassed();
        IsLastLapValid = allCheckpoints;

        float lapTime = CurrentLapTime;
        CurrentLapTime = 0f;
        _checkpointManager?.ResetCheckpoints();

        if (!IsLastLapValid) return;

        LapCount++;
        LastLapTime = lapTime;

        OnLapCompleted?.Invoke(LastLapTime);

        if (LastLapTime < BestLapTime)
        {
            BestLapTime = LastLapTime;
            OnNewBestLap?.Invoke(BestLapTime);
        }
    }

    public void ResetTimer()
    {
        CurrentLapTime = 0f;
        BestLapTime = Mathf.Infinity;
        LastLapTime = 0f;
        LapCount = 0;
        IsRaceStarted = false;
        IsLastLapValid = false;
        _checkpointManager?.ResetCheckpoints();
    }
}
