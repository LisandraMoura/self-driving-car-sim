using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class MenuOptions : MonoBehaviour
{
    private int track = 0;
    private Outline[] outlines;

    [Header("Pre-Session Setup")]
    public InputField playerNameInput;
    public Text savePathText;

    private string _selectedSavePath = "";

    public void Start ()
    {
        outlines = GetComponentsInChildren<Outline>();
		if (outlines.Length > 0)
		{
			outlines [0].effectColor = new Color (0, 0, 0);
		}

        // Restore last used name
        if (playerNameInput != null)
            playerNameInput.text = PlayerPrefs.GetString("PlayerName", "");
    }

    public void SelectSaveFolder()
    {
        SimpleFileBrowser.ShowLoadDialog(
            (path) => {
                _selectedSavePath = path;
                if (savePathText != null)
                    savePathText.text = _selectedSavePath;
            },
            null,
            true,
            null,
            "Selecionar pasta para dados",
            "Selecionar"
        );
    }

	public void ControlMenu()
	{
		SceneManager.LoadScene ("ControlMenu");
	}

	public void MainMenu()
	{
		Debug.Log ("go to main menu");
		SceneManager.LoadScene ("MenuScene");
	}

    void SaveSessionConfig(bool isTraining)
    {
        string name = playerNameInput != null ? playerNameInput.text.Trim() : "Jogador";
        if (name == "") name = isTraining ? "Humano" : "IA";
        PlayerPrefs.SetString("PlayerName", name);
        PlayerPrefs.SetString("SavePath", _selectedSavePath);
        PlayerPrefs.SetInt("IsTraining", isTraining ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void StartDrivingMode()
    {
        SaveSessionConfig(true);
        if (track == 0) {
            SceneManager.LoadScene("LakeTrackTraining");
        } else {
            SceneManager.LoadScene("JungleTrackTraining");
        }
    }

    public void StartAutonomousMode()
    {
        SaveSessionConfig(false);
        if (track == 0) {
            SceneManager.LoadScene("LakeTrackAutonomous");
        } else {
            SceneManager.LoadScene("JungleTrackAutonomous");
        }
    }

    public void SetLakeTrack()
    {
        outlines [0].effectColor = new Color (0, 0, 0);
        outlines [1].effectColor = new Color (255, 255, 255);
        track = 0;
    }

    public void SetMountainTrack()
    {
        track = 1;
        outlines [1].effectColor = new Color (0, 0, 0);
        outlines [0].effectColor = new Color (255, 255, 255);
    }

}
