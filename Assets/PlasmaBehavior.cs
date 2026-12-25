using UnityEngine;

public class PlasmaBehavior : MonoBehaviour
{
    private Rigidbody2D rb;

    public float speed = 2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        int startY = Random.Range(0,2) * 2 - 1;
        int startX = Random.Range(0,2) * 2 - 1;
        Debug.Log($"{startX}, {startY}");
        rb.linearVelocity = new Vector2(startX, startY) * speed;
    }

    void Update()
    {

    }

}
