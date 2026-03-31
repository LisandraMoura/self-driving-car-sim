using UnityEngine;
using UnityEngine.UI;

public class RaceHUD : MonoBehaviour
{
    [Header("Referências")]
    public LapTimer lapTimer;

    [Header("Textos")]
    public Text currentLapText;
    public Text bestLapText;
    public Text lastLapText;
    public Text lapCountText;

    [Header("Flash ao bater recorde")]
    public Color defaultColor = Color.white;
    public Color bestLapColor = Color.yellow;
    public float flashDuration = 2f;

    private float _flashTimer;
    private bool _flashing;

    void Start()
    {
        if (lapTimer == null)
            lapTimer = FindObjectOfType<LapTimer>();

        lapTimer.OnLapCompleted += OnLapCompleted;
        lapTimer.OnNewBestLap += OnNewBestLap;

        UpdateStaticTexts();
    }

    void Update()
    {
        if (currentLapText != null)
            currentLapText.text = FormatTime(lapTimer.CurrentLapTime);

        if (_flashing)
        {
            _flashTimer -= Time.deltaTime;
            if (_flashTimer <= 0f)
            {
                _flashing = false;
                SetBestLapColor(defaultColor);
            }
        }
    }

    void OnLapCompleted(float time)
    {
        UpdateStaticTexts();
    }

    void OnNewBestLap(float time)
    {
        UpdateStaticTexts();
        _flashing = true;
        _flashTimer = flashDuration;
        SetBestLapColor(bestLapColor);
    }

    void UpdateStaticTexts()
    {
        if (bestLapText != null)
            bestLapText.text = "Melhor: " + (lapTimer.BestLapTime == Mathf.Infinity ? "--:--.---" : FormatTime(lapTimer.BestLapTime));

        if (lastLapText != null)
            lastLapText.text = "Última: " + (lapTimer.LastLapTime == 0f ? "--:--.---" : FormatTime(lapTimer.LastLapTime));

        if (lapCountText != null)
            lapCountText.text = "Volta: " + lapTimer.LapCount;
    }

    void SetBestLapColor(Color color)
    {
        if (bestLapText != null)
            bestLapText.color = color;
    }

    string FormatTime(float seconds)
    {
        int minutes = (int)(seconds / 60f);
        float secs = seconds % 60f;
        return string.Format("{0:00}:{1:00.000}", minutes, secs);
    }

    void OnDestroy()
    {
        if (lapTimer != null)
        {
            lapTimer.OnLapCompleted -= OnLapCompleted;
            lapTimer.OnNewBestLap -= OnNewBestLap;
        }
    }
}
