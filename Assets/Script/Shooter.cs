using UnityEngine;

public class Shooter : MonoBehaviour
{
    public GameObject bullet_prefab;
    public float shoot_interval = 2.0f;
    private float timer;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0.0f)
        {
            timer = shoot_interval;
            Instantiate(bullet_prefab, transform.position, transform.rotation);
        }
    }
}
