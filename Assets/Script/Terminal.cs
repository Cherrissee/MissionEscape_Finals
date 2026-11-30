using UnityEngine;
using UnityEngine.UI;

public class Terminal : MonoBehaviour
{
    public bool is_activated = false;
    public Material activated_mat;
    public Slider progress;

    void Update() {
        if (Input.GetKeyUp(KeyCode.E) && !is_activated) {
            progress.value = 0;
        }

        if (progress.value >= progress.maxValue) {
            is_activated = true;
            GetComponentInChildren<MeshRenderer>().material = activated_mat;
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<PlayerMovement>()) {
            progress.gameObject.SetActive(false);
        }
    }

    public void OnTriggerStay(Collider other) {
        if (other.GetComponent<PlayerMovement>()) {
            progress.gameObject.SetActive(true);
            if (is_activated) {
                return;
            }

            if (Input.GetKey(KeyCode.E))
            {
                progress.value += 2;
            }
        }
    }
}
