using UnityEngine;
using UnityEngine.SceneManagement;
using UnityStandardAssets.Vehicles.Car;
using System;
using System.Collections;
using System.IO;

public class SessionManager : MonoBehaviour
{
    [Header("Referências")]
    public LapTimer lapTimer;
    public PodiumUI podiumUI;
    public UISystem uiSystem;
    public GameObject raceHUD;

    private CarController _carController;
    private string _playerName;
    private string _savePath;
    private bool _isTraining;
    private bool _sessionDone;

    public static readonly string ResultFile = "race_result.json";

    void Start()
    {
        _playerName = PlayerPrefs.GetString("PlayerName", "Jogador");
        _savePath = PlayerPrefs.GetString("SavePath", "");
        _isTraining = PlayerPrefs.GetInt("IsTraining", 1) == 1;

        _carController = FindObjectOfType<CarController>();

        // Auto-start recording in training mode if save path was set
        if (_isTraining && _savePath != "" && _carController != null)
        {
            _carController.SetSaveLocation(_savePath);
            _carController.IsRecording = true;
        }

        lapTimer.OnLapCompleted += OnLapCompleted;

        // Clear previous result for this mode at session start
        ClearMyResult();

        // Start broadcasting current lap time so the other session can monitor
        StartCoroutine(BroadcastCurrentLapTime());
    }

    IEnumerator BroadcastCurrentLapTime()
    {
        while (!_sessionDone)
        {
            UpdateCurrentLapTime(lapTimer.CurrentLapTime);
            yield return new WaitForSeconds(1f);
        }
    }

    void UpdateCurrentLapTime(float current)
    {
        string path = GetResultPath();
        RaceResultData data = LoadResultData(path);

        ResultEntry mine = _isTraining ? data.human : data.ai;
        if (mine == null) mine = new ResultEntry { name = _playerName, mode = _isTraining ? "human" : "ai" };
        mine.currentLapTime = current;

        if (_isTraining)
            data.human = mine;
        else
            data.ai = mine;

        File.WriteAllText(path, JsonUtility.ToJson(data, true));
    }

    void OnLapCompleted(float lapTime)
    {
        if (_sessionDone) return;
        _sessionDone = true;

        // Stop recording
        if (_carController != null)
            _carController.IsRecording = false;

        // Save final result
        SaveResult(lapTime);

        // Hide race HUD and show podium
        if (raceHUD != null)
            raceHUD.SetActive(false);

        podiumUI.Show(_playerName, lapTime, _isTraining);
    }

    void SaveResult(float lapTime)
    {
        string path = GetResultPath();
        RaceResultData data = LoadResultData(path);

        ResultEntry entry = new ResultEntry
        {
            name = _playerName,
            time = lapTime,
            currentLapTime = lapTime,
            timestamp = DateTime.Now.ToString("o"),
            mode = _isTraining ? "human" : "ai",
            completed = true
        };

        if (_isTraining)
            data.human = entry;
        else
            data.ai = entry;

        File.WriteAllText(path, JsonUtility.ToJson(data, true));
    }

    void ClearMyResult()
    {
        string path = GetResultPath();
        RaceResultData data = LoadResultData(path);

        ResultEntry blank = new ResultEntry
        {
            name = _playerName,
            mode = _isTraining ? "human" : "ai",
            completed = false,
            currentLapTime = 0f,
            time = 0f
        };

        if (_isTraining)
            data.human = blank;
        else
            data.ai = blank;

        File.WriteAllText(path, JsonUtility.ToJson(data, true));
    }

    public static RaceResultData LoadResultData(string path)
    {
        if (File.Exists(path))
        {
            try { return JsonUtility.FromJson<RaceResultData>(File.ReadAllText(path)); }
            catch { }
        }
        return new RaceResultData();
    }

    public static string GetResultPath()
    {
        return Path.Combine(Application.persistentDataPath, ResultFile);
    }

    void OnDestroy()
    {
        if (lapTimer != null)
            lapTimer.OnLapCompleted -= OnLapCompleted;
    }
}

[Serializable]
public class RaceResultData
{
    public ResultEntry human;
    public ResultEntry ai;
}

[Serializable]
public class ResultEntry
{
    public string name;
    public float time;
    public float currentLapTime;
    public string timestamp;
    public string mode;
    public bool completed;
}
