using UnityEngine;
using System.Collections.Generic;

public class CheckpointManager : MonoBehaviour
{
    [Header("Config")]
    public int totalCheckpoints = 4;

    private HashSet<int> _passed = new HashSet<int>();

    public int PassedCount => _passed.Count;

    public void RegisterPass(int checkpointID)
    {
        _passed.Add(checkpointID);
    }

    public bool AllCheckpointsPassed()
    {
        return _passed.Count >= totalCheckpoints;
    }

    public void ResetCheckpoints()
    {
        _passed.Clear();
    }
}
