using UnityEngine;


public class AnimalMovement : MonoBehaviour
{
    //public GameObject animalPrefab; 
    
    public float moveSpeed = 1f;
    public float moveDistance = 2f;
    private float pushDistance;
    private bool isCaught = false;

    private bool pushAllowed = true;
    // Spawn position
    // private Vector2 spawnPosition;
    //private Vector2 startPosition;
    
    // Determine when it turns around
    private float leftLimit;
    private float rightLimit;
    private int direction = 1;
    
    private SpriteRenderer SpriteRenderer;

    void Start()
    {
        float startX = transform.position.x;
        leftLimit = startX - moveDistance;
        rightLimit = startX + moveDistance;
        
        SpriteRenderer = this.GetComponent<SpriteRenderer>();
    }

    void Update()
    {

        if (!isCaught && !Timer.isGameOver)   // freeze once time over
        {
            MoveAnimal();
        }
    }

    /// <summary>
    /// Animal move back and forth
    /// </summary>
    private void MoveAnimal()
    {
        // Move X direction
        this.transform.Translate(Vector2.right * (direction * moveSpeed * Time.deltaTime), Space.World);
        
        // Turn around at the limits, and clamp so it can't overshoot and flip-flop
        float x = transform.position.x;

        if (x >= rightLimit)
        {
            direction = -1;
            transform.position = new Vector3(rightLimit, transform.position.y, transform.position.z);
            pushAllowed = true; //reset

        }
        else if (x <= leftLimit)
        {
            direction = 1;
            transform.position = new Vector3(leftLimit, transform.position.y, transform.position.z);
            pushAllowed = true; //reset

        }

        // Face the way it walks (swap the condition if your art faces the other way)
        SpriteRenderer.flipX = (direction == -1);
        
    }
    public void beenCaught()
    {
        isCaught = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        //Debug.Log("Animal touched " + other.name + ", parent: " + other.transform.parent);

        // Skip unless other has an Items component
        if (other.GetComponent<Items>() != null && other.GetComponent<Tnt>() == null)
        {
            // Skip if other.transform.parent != null (the claw is holding it)
            Transform parent = other.transform.parent;
            if (parent != null && parent.GetComponent<Claw>() != null)
            {
                return;
            }
            else
            {
                if (pushAllowed)
                {
                    // Shove it in the animal's walking direction
                    other.transform.position += Vector3.right * direction * Random.Range(1.0f, 1.5f);
                    pushAllowed = false;
                }

            }
        }

    }
}
