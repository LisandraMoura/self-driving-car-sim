using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Config")]
    public int checkpointID = 0;

    private CheckpointManager _manager;

    void Start()
    {
        _manager = FindObjectOfType<CheckpointManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (_manager != null)
            _manager.RegisterPass(checkpointID);
    }
}
