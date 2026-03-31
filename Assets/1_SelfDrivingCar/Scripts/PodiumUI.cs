using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PodiumUI : MonoBehaviour
{
    [Header("Painel")]
    public GameObject podiumPanel;

    [Header("Textos")]
    public Text titleText;
    public Text firstPlaceText;
    public Text secondPlaceText;
    public Text waitingText;

    [Header("Cores")]
    public Color winnerColor = Color.yellow;
    public Color loserColor = Color.white;

    [Header("Config")]
    public float pollInterval = 1f;
    public float hardTimeout = 300f; // 5 min — só se o outro travar completamente

    private string _myName;
    private float _myTime;
    private bool _isTraining;

    void Awake()
    {
        podiumPanel.SetActive(false);
    }

    public void Show(string playerName, float lapTime, bool isTraining)
    {
        _myName = playerName;
        _myTime = lapTime;
        _isTraining = isTraining;

        podiumPanel.SetActive(true);
        StartCoroutine(WaitForOtherAndShowPodium());
    }

    IEnumerator WaitForOtherAndShowPodium()
    {
        waitingText.gameObject.SetActive(true);
        firstPlaceText.gameObject.SetActive(false);
        secondPlaceText.gameObject.SetActive(false);
        titleText.text = "Aguardando resultado...";

        string path = SessionManager.GetResultPath();
        float elapsed = 0f;

        while (elapsed < hardTimeout)
        {
            RaceResultData data = SessionManager.LoadResultData(path);
            ResultEntry other = _isTraining ? data.ai : data.human;

            if (other != null)
            {
                // Outro terminou normalmente
                if (other.completed)
                {
                    ShowPodium(data);
                    yield break;
                }

                // Matematicamente impossível: tempo atual do outro já passou o meu
                if (other.currentLapTime > _myTime && other.currentLapTime > 0f)
                {
                    ShowPodiumWinner(data);
                    yield break;
                }
            }

            yield return new WaitForSeconds(pollInterval);
            elapsed += pollInterval;
        }

        // Hard timeout: outro nunca terminou
        ShowTimeout();
    }

    void ShowPodium(RaceResultData data)
    {
        bool humanWon = data.human.time < data.ai.time;

        titleText.text = humanWon ? "Humano venceu!" : "IA venceu!";

        ResultEntry first = humanWon ? data.human : data.ai;
        ResultEntry second = humanWon ? data.ai : data.human;

        waitingText.gameObject.SetActive(false);
        firstPlaceText.gameObject.SetActive(true);
        secondPlaceText.gameObject.SetActive(true);

        firstPlaceText.text = "1o  " + FormatEntry(first.name, first.time);
        firstPlaceText.color = winnerColor;

        secondPlaceText.text = "2o  " + FormatEntry(second.name, second.time);
        secondPlaceText.color = loserColor;
    }

    void ShowPodiumWinner(RaceResultData data)
    {
        // O outro ainda não terminou mas já não pode ganhar
        ResultEntry me = _isTraining ? data.human : data.ai;
        ResultEntry other = _isTraining ? data.ai : data.human;

        titleText.text = _isTraining ? "Humano venceu!" : "IA venceu!";

        waitingText.gameObject.SetActive(false);
        firstPlaceText.gameObject.SetActive(true);
        secondPlaceText.gameObject.SetActive(true);

        firstPlaceText.text = "1o  " + FormatEntry(_myName, _myTime);
        firstPlaceText.color = winnerColor;

        secondPlaceText.text = "2o  " + (other != null ? other.name : "Outro") + "   (não finalizou)";
        secondPlaceText.color = loserColor;
    }

    void ShowTimeout()
    {
        titleText.text = "Resultado";

        waitingText.gameObject.SetActive(false);
        firstPlaceText.gameObject.SetActive(true);
        secondPlaceText.gameObject.SetActive(true);

        firstPlaceText.text = "1o  " + FormatEntry(_myName, _myTime);
        firstPlaceText.color = winnerColor;

        secondPlaceText.text = "2o  Outro jogador não finalizou";
        secondPlaceText.color = loserColor;
    }

    string FormatEntry(string name, float time)
    {
        int minutes = (int)(time / 60f);
        float secs = time % 60f;
        return string.Format("{0}   {1:00}:{2:00.000}", name, minutes, secs);
    }
}
