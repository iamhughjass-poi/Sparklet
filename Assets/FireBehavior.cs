using UnityEngine;

public class FireBehavior : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector2(Mathf.Cos((Time.time * Mathf.PI) / 5f ) * 2.5f,Mathf.Sin((Time.time * Mathf.PI) / 5f ) * 2.5f);
    }
}
