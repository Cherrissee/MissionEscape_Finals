using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public Transform camera;
    private Vector3 cam_angle;
    public GameObject ui_doc;

    private bool show_cursor = false;
    public float sensitivty;

    public void Start() {
        LockCursor_onEscUI();
    }

    public void Update() {  
        if (Input.GetKeyDown(KeyCode.Escape)) {
            show_cursor = !show_cursor;
            if (!show_cursor) {
                ui_doc.SetActive(false);
                LockCursor_onEscUI();
            }
            else {
                ui_doc.SetActive(true);
                UnlockCursor_onEscUI();
            }
        }

        if (show_cursor) { return; }
        camera.position = transform.position;

        Vector2 delta = Input.mousePositionDelta;
        delta.Normalize();
        delta *= sensitivty;

        cam_angle += new Vector3(-delta.y, delta.x, 0);
        cam_angle.x = Mathf.Clamp(cam_angle.x, 0, 90);
        camera.rotation = Quaternion.Euler(cam_angle);   
        
    }

    public void LockCursor_onEscUI() {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void UnlockCursor_onEscUI() {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

}
