using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    public static GameUI instance;
    public int hp_value = 0;
    public float remaining_time;

    public const float start_time = 31.0f;
    public const int start_hp = 5;

    private Label hp = null;
    private Label timer = null;
    private Label terminal = null;
    private bool time_check;

    public void Awake() {
        if (instance == null) {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else {
            Destroy(gameObject);
        }
    }

    public void Start()
    {
        refresh();
    }

    public void Update() {
        hp.text = "HP : " + hp_value;

        update_timer();
        if (remaining_time <= 0) {
            time_check = !time_check;
            timer.text = "0:00";
            if (!GameManager.instance.gameover) {
                GameManager.instance.failure_reason = "Out of Time.";
                SceneManager.LoadScene("FeedbackScene");
            }
        }

        if (hp_value <= 0 && !GameManager.instance.gameover)
        {
            GameManager.instance.failure_reason = "HP is zero.";
            SceneManager.LoadScene("FeedbackScene");  
        }

        terminal.text = " Terminal Activated: " + GameManager.instance.terminal_activated;
    }

    public void OnEnable() {
        VisualElement root = gameObject.GetComponent<UIDocument>().rootVisualElement;

        hp = root.Q<Label>("HP");
        timer = root.Q<Label>("Time");
        terminal = root.Q<Label>("Terminal");
    }

    public void refresh() {
        time_check = true;
        GameManager.instance.gameover = false;
        remaining_time = start_time;
        hp_value = start_hp;
    }

    public void update_timer() {
        if (time_check && !GameManager.instance.gameover) {
            remaining_time -= Time.deltaTime;
            int minutes = Mathf.FloorToInt(remaining_time / 60);
            int seconds = Mathf.FloorToInt(remaining_time % 60);
            timer.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }   
    }
}
