using UnityEngine;

public class EnergyBehavior : MonoBehaviour
{
    private int quadrant;
    public GameObject spark;
   
    void Start()
    {
        calculatePosition();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void calculatePosition()
    {
        quadrant = Random.Range(1,4);
        Debug.Log(quadrant);

        if(quadrant == 1)
        {
            transform.position = new Vector2(Random.Range(1,4), Random.Range(1,4));
        }
        else if (quadrant == 2)
        {
            transform.position = new Vector2(Random.Range(1,4) * -1, Random.Range(1,4));
        }
        else if (quadrant == 3)
        {
            transform.position = new Vector2(Random.Range(1,4), Random.Range(1,4) * -1);
        }
        else if (quadrant == 4)
        {
            transform.position = new Vector2(Random.Range(1,4) * -1, Random.Range(1,4) * -1);
        }
    }

    public void spawnNewSpark()
    {
        Instantiate(spark);
        Destroy(gameObject);
    }
}
