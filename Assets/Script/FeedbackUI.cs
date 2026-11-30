using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class FeedbackUI : MonoBehaviour
{
    public VisualTreeAsset win_screen;
    public int activated;
    public int final_score;

    /*
    Constants:
        Per Terminal Activate   -> +500
        Per Damage Taken        -> -250

    Multipliers on completion:
        max HP                  -> 2x
        Remaining_time <= 10.0  -> 0.5x
    */

    void Start() {
        UnlockCursor();
        GameManager.instance.gameover = true;
        activated = GameManager.instance.terminal_activated;

        int flat_score = activated * 500;
        flat_score -= (GameUI.start_hp - GameUI.instance.hp_value) * 250;

        float mult_score = 1.0f;
        mult_score += (GameUI.instance.hp_value == GameUI.start_hp) ? 1.0f : 0.0f;
        mult_score -= (GameUI.instance.remaining_time <= 10.0f) ? 0.5f : 0.0f;

        final_score = (int)(flat_score * mult_score);
        final_score = Mathf.Clamp(final_score, 0, 999999);

        if (GameUI.instance != null)
            Destroy(GameUI.instance.gameObject);

        if (activated == 3) {
            GetComponent<UIDocument>().visualTreeAsset = win_screen;
            win_recap();
            update_ui();
            return;
        }
        
        lose_recap();
        update_ui();
    }

    public void win_recap() {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        Label objective = root.Q<Label>("Terminal");
        objective.text = "Terminal Activated: " + activated + " / 3 " ;

        Label complete_time = root.Q<Label>("CompletionTime");
        complete_time.text = "You finished in " + (int)(GameUI.start_time - GameUI.instance.remaining_time) + "s";
    }

    public void lose_recap() {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        Label objective = root.Q<Label>("Terminal");
        objective.text = "Terminal Activated: " + activated + " / 3 " ;

        Label rundown = root.Q<Label>("Rundown");
        rundown.text = "Reason Failed: " + GameManager.instance.failure_reason;
    }
    
    public void update_ui() {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        Label score_label = root.Q<Label>("Score");
        score_label.text = "Score: " + final_score;

        Button button_retry = root.Q<Button>("Retry");
        button_retry.clicked += on_retry;

        Button button_menu = root.Q<Button>("Menu");
        button_menu.clicked += on_menu;
    }

    public void on_retry() {
        SceneManager.LoadScene("GameScene");
    }
    public void on_menu() {
        SceneManager.LoadScene("MainMenu");
    }

    public void UnlockCursor() {
        UnityEngine.Cursor.visible = true;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
    }
}
