using UnityEngine;
using UnityEngine.SceneManagement;

public class Exit : MonoBehaviour
{
    public GameObject effect;

    void Start() {
        GameManager.instance.exit = gameObject;
    }

    public void OnTriggerStay(Collider other) {
        if (other.GetComponent<PlayerMovement>()) {
            if (Input.GetKey(KeyCode.E)) {
                SceneManager.LoadScene("FeedbackScene");
            }
        }
    }
}
