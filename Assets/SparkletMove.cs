using UnityEngine;

public class SparkletMove : MonoBehaviour
{
    private float moveX;
    private float moveY;
    private Rigidbody2D body;
    public float acceleration;
    public float speed;
    private bool rightFacing = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.A))
        {
            moveX = -1 * speed;
            if (rightFacing == true)
            {
            SpriteFlip();
            }
        }
        else if (Input.GetKey(KeyCode.D))
        {
            moveX = speed;
            if (rightFacing == false)
            {
            SpriteFlip();
            }
        }
        else
        {
            moveX = 0f;
        }

        if(Input.GetKey(KeyCode.S))
        {
            moveY = -1 * speed;
        }
        else if (Input.GetKey(KeyCode.W))
        {
            moveY = speed;
        }
        else
        {
            moveY = 0f;
        }


    }

    void SpriteFlip()
    {
        rightFacing = !rightFacing;
        Vector2 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;

    }
    void FixedUpdate() 
    {
        body.AddForce(Vector2.right * moveX * acceleration, ForceMode2D.Force);
        body.AddForce(Vector2.up * moveY * acceleration, ForceMode2D.Force);
    }

    void OnTriggerEnter2D (Collider2D collision)
    {
        if (collision == collision.CompareTag("Spark"))
        {
            collision.GetComponent<EnergyBehavior>().spawnNewSpark();
        }
    }
}
