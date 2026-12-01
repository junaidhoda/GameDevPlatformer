
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    void Start()
    {
        AddHowToPlayButton();
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main");
    }

    public void ShowHowToPlay()
    {
        HowToPlayMenu.Show();
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game clicked!");
        Application.Quit();
    }

    // Copies the Play button to make a "How to Play" button between Play and Quit,
    // and moves Quit down to make room.
    void AddHowToPlayButton()
    {
        GameObject play = GameObject.Find("PlayButton");
        GameObject quit = GameObject.Find("QuitButton");
        if (play == null || quit == null || GameObject.Find("HowToPlayButton") != null) return;

        GameObject howTo = Instantiate(play, play.transform.parent);
        howTo.name = "HowToPlayButton";
        howTo.transform.SetSiblingIndex(play.transform.GetSiblingIndex() + 1);

        RectTransform playRect = (RectTransform)play.transform;
        RectTransform howToRect = (RectTransform)howTo.transform;
        RectTransform quitRect = (RectTransform)quit.transform;
        float gap = playRect.anchoredPosition.y - quitRect.anchoredPosition.y;
        howToRect.anchoredPosition = quitRect.anchoredPosition;
        quitRect.anchoredPosition -= new Vector2(0f, gap);

        Button button = howTo.GetComponent<Button>();
        button.onClick = new Button.ButtonClickedEvent(); // drop the copied "Play" click
        button.onClick.AddListener(ShowHowToPlay);

        TMP_Text label = howTo.GetComponentInChildren<TMP_Text>();
        if (label != null) label.text = "HOW TO PLAY";
    }
}
