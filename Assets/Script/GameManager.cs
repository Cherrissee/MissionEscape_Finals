using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameObject ui;
    public GameObject exit;
    public int terminal_activated = 0;
    public bool gameover = false;
    public string failure_reason = "";

    public void Awake() {
        if (instance == null) {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else {
            Destroy(gameObject);
        }
    }

    void Update() {
        terminal_activated = 0;
        foreach (Terminal obj in GameObject.FindObjectsByType<Terminal>()) {
            if (obj.is_activated)
            {
                terminal_activated++;
            }
        }

        if (terminal_activated >= 3) {
            exit.GetComponent<BoxCollider>().enabled = true;
            exit.GetComponent<Exit>().effect.SetActive(true);
        }
    }
}
