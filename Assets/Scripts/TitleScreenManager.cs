using UnityEngine;
using UnityEngine.SceneManagement;
public class TitleScreenManager : MonoBehaviour
{
    public GameObject titleScreenPanel;
    public GameObject controlsPanel;
    public GameObject endScreenPanel;
    public GameObject gameplayWorld;
    public GameObject[] gameplayHUDObjects;

    void Awake()
    {
        Cursor.visible = true;

        if (titleScreenPanel != null) titleScreenPanel.SetActive(true);
        if (controlsPanel != null) controlsPanel.SetActive(false);
        if (endScreenPanel != null) endScreenPanel.SetActive(false);

        SetGameplayActive(false);
    }

    public void StartGame()
    {
        if (titleScreenPanel != null) titleScreenPanel.SetActive(false);
        if (controlsPanel != null) controlsPanel.SetActive(false);
        if (endScreenPanel != null) endScreenPanel.SetActive(false);

        SetGameplayActive(true);
    }

    public void OpenControls()
    {
        if (controlsPanel != null) controlsPanel.SetActive(true);
    }

    public void CloseControls()
    {
        if (controlsPanel != null) controlsPanel.SetActive(false);
    }

    public void ShowEndScreen()
    {
        Cursor.visible = true;
        SetGameplayActive(false);

        if (endScreenPanel != null)
        {
            endScreenPanel.SetActive(true);
        }
    }

    public void ReturnToTitle()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void SetGameplayActive(bool active)
    {
        if (gameplayWorld != null) gameplayWorld.SetActive(active);

        if (gameplayHUDObjects == null) return;
        foreach (GameObject obj in gameplayHUDObjects)
        {
            if (obj != null) obj.SetActive(active);
        }
    }
}