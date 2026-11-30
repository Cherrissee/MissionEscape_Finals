using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 10;
    public float speed = 20.0f;
    private float lifetime = 3.0f;

    void Update()
    {
        lifetime -= Time.deltaTime;
        if (lifetime <= 0.0)
        {
            Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        transform.position += transform.right * speed;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMovement>()) {
            GameUI.instance.hp_value -= damage;
            Destroy(gameObject);
        }
    }
}
