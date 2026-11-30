using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameMenuUI : MonoBehaviour
{
    private void OnEnable() {
        VisualElement root = gameObject.GetComponent<UIDocument>().rootVisualElement;

        Button button_retry = root.Q<Button>("Retry");
        button_retry.clicked += on_retry;

        Button button_menu = root.Q<Button>("MainMenu");
        button_menu.clicked += on_menu;

        Button button_quit = root.Q<Button>("Quit");
        button_quit.clicked += on_quit;
    }

    public void on_retry() {
        SceneManager.LoadScene("GameScene");
    }
    public void on_menu() {
        SceneManager.LoadScene("MainMenu");
    }
    public void on_quit() {
        Application.Quit();
        #if UNITY_EDITOR
            EditorApplication.isPlaying = false;
        #endif
    }
}
