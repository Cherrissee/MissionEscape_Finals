using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MenuUI : MonoBehaviour
{
    public GameObject help_ui;

    private void OnEnable() {
        if (GameUI.instance != null)
        {
            Destroy(GameUI.instance.gameObject);
        }

        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        Button button_play = root.Q<Button>("Play");
        button_play.clicked += on_play;

        Button button_help = root.Q<Button>("HelpPlay");
        button_help.clicked += on_help;

        Button button_quit = root.Q<Button>("Quit");
        button_quit.clicked += on_quit;
    }

    public void on_play() {
        SceneManager.LoadScene("GameScene");
    }

    public void on_help() {
        help_ui.SetActive(true);
    }
    
    public void on_quit() {
        Application.Quit();
        #if UNITY_EDITOR
            EditorApplication.isPlaying = false;
        #endif
    }
}
