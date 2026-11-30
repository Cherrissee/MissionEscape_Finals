using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Transform camera;
    private Vector3 input;
    public Rigidbody rb;

    public float speed;
    public float gravity;
    public float turn_speed;
    private float player_angle;
    public Vector2 cam_dir;
    public Vector2 right;

    void Start()
    {
        GameUI.instance.refresh();
    }

    public void Update() {
        float cam_y = camera.localEulerAngles.y * Mathf.Deg2Rad;
        cam_dir = new Vector2(Mathf.Sin(cam_y), Mathf.Cos(cam_y));
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");
        
        right = new Vector2(cam_dir.y, -cam_dir.x);
        input = right * input.x + cam_dir * input.y;
        input.Normalize();

        if (input.x != 0 || input.y != 0) {
            Vector2 dir = new Vector2(input.x, input.y).normalized;
            float angle = Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;
            player_angle = Mathf.LerpAngle(player_angle, angle, Time.deltaTime * turn_speed);
        }
        transform.rotation = Quaternion.Euler(0f, player_angle, 0f);

    }

    public void FixedUpdate() {
        rb.linearVelocity = new Vector3(input.x, gravity, input.y) * speed;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(255, 0, 0);
        Gizmos.DrawRay(transform.position, new Vector3(right.x, 0, right.y) * 5.0f);
        Gizmos.color = new Color(0, 255, 0);
        Gizmos.DrawRay(transform.position, new Vector3(cam_dir.x, 0, cam_dir.y) * 5.0f);
    }
}
