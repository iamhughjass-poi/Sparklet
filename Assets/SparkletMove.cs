using UnityEngine;

public class SparkletMove : MonoBehaviour
{
    private float moveX;
    private float moveY;
    private Rigidbody2D body;
    public float acceleration;
    public float speed;
    private bool rightFacing = true;
    public Transform Jetpack;
    [SerializeField] public ParticleSystem JetParticleUp;
    [SerializeField] public ParticleSystem JetParticleDown;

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

        var emissionUp = JetParticleUp.emission;
        var emissionDown = JetParticleDown.emission;
        emissionUp.enabled = false;
        emissionDown.enabled = false;

        if(Input.GetKey(KeyCode.S))
        {
            moveY = -1 * speed;
            emissionUp.enabled = true;
        }
        else if (Input.GetKey(KeyCode.W))
        {
            moveY = speed;
            emissionDown.enabled = true;
        }
        else
        {
            moveY = 0f;
        emissionUp.enabled = false;
        emissionDown.enabled = false;
        }
    }
    void SpriteFlip()
    {
        rightFacing = !rightFacing;
        Vector2 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
            Vector2 JetpackScale = Jetpack.localScale;
            JetpackScale.x *= -1;
            Jetpack.localScale = JetpackScale;

    }
    void FixedUpdate() 
    {
        Jetpack.position = transform.position;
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

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
        
}

