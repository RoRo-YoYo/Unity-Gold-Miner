using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioClip))]
[RequireComponent(typeof(Rigidbody2D))]
public class Claw : MonoBehaviour
{
    public Rigidbody2D rigidBody;
    public AudioClip moneyScore;
    public AudioClip explosiveTnt;
    public AudioClip caughtRock;

    /// Claw: Velocity, degree, angle, max distance
    private float clawSwingVelocity = 1f;
    private float clawMovingVelocity = 10f;

    private float clawDegreeAngle = 70f;
    private float clawMaxDistance = 10f;
    private Vector3 targetPosition;

    private Transform pivot;
    private Vector3 startLocalPos;
    private Vector3 shootStartPosition;
    
    // the item currently attached, if any
    private Items caughtItem = null;   

    // Track the current action
    private enum State { Swinging, Shooting, Reeling}
    private State currentState = State.Swinging;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pivot = transform.parent;              // Grab the ClawPivot parent
        startLocalPos = transform.localPosition; 
        rigidBody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Timer.isGameOver) return; // Freeze when time over
        
        
        if (currentState == State.Swinging)
        {
            clawMovingVelocity = 10f; // Reset speed

            //Debug.Log("State: Swinging");

            rotateClaw();
                
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                currentState = State.Shooting;
                shootStartPosition = transform.position;

            }
        }
        else if (currentState == State.Shooting)
        {
            //Debug.Log("State: Shooting");

            // If reach max distance or collided with an rock/cold/animal
            shootingClaw();

            // If reach max distance, reel back claw
            if ((Vector3.Distance(shootStartPosition, transform.position) >= clawMaxDistance))
            {
                currentState = State.Reeling;
            }
        }
        else if (currentState == State.Reeling)
        {
            //Debug.Log("State: Reeling");

            clawReeling();

            // If claw is back to start position, start swinging
            if (Vector3.Distance(startLocalPos, transform.localPosition) < 0.01f)
            {
                itemCaught();                 // handle the item (if any) on arrival
                currentState = State.Swinging;
            }        
        }
    }

    void FixedUpdate()
    {
    }

    /// <summary>
    /// Continuously rotate the claw
    /// </summary>
    void rotateClaw() 
    {
        // Smoothly oscillates between -maxAngle and +maxAngle
        float angle = clawDegreeAngle * Mathf.Sin(Time.time * clawSwingVelocity);
            
        // Apply the rotation 
        rigidBody.transform.rotation = Quaternion.Euler(0, 0, angle);
    }
    
    /// <summary>
    /// Starts shooting it down
    /// </summary>
    void shootingClaw() 
    {
        //transform.localPosition += Vector3.down * (clawMovingVelocity * Time.deltaTime);
        transform.position += -transform.up * (clawMovingVelocity * Time.deltaTime);
    }
    
    /// <summary>
    /// Pull back claw
    /// </summary>
    void clawReeling()
    {
        // Pull back toward the starting position at the winch
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, 
                                                        startLocalPos, 
                                                        clawMovingVelocity * Time.deltaTime
        );
    }

    /// <summary>
    /// Item caught
    /// </summary>
    void OnTriggerEnter2D(Collider2D  other)
    {
        // Only catch while shooting, and only one item per throw
        if (currentState != State.Shooting || caughtItem != null) return;

        if (other.GetComponent<Items>() != null)
        {
            //Debug.Log("Item Caught");

            // Check if it's TNT. Explode if so
            if (other.GetComponent<Tnt>() != null)
            {
                //Debug.Log("TNT Caught");
                Tnt tntObject= other.GetComponent<Tnt>();   
                AudioSource.PlayClipAtPoint(explosiveTnt, tntObject.transform.position);

                tntObject.Boom();
                currentState = State.Reeling;
            }
            
            else {
                
                // Check if it's TNT. Explode if so
                if (other.GetComponent<AnimalMovement>() != null)
                {
                    AnimalMovement animalMovement = other.GetComponent<AnimalMovement>();
                    animalMovement.beenCaught();
                }

                caughtItem = other.GetComponent<Items>();

                // Stop the item's own physics
                other.enabled = false;
                Rigidbody2D itemRb = other.attachedRigidbody;
                if (itemRb != null) itemRb.simulated = false;

                // Change reel back speed, if any;
                clawMovingVelocity = caughtItem.GetReelBackSpeed();

                caughtItem.transform.SetParent(transform); // item is now a child of the claw
                currentState = State.Reeling;
            }
        }

    }
    
    public void itemCaught() {
        if (caughtItem == null)
        {
            //Debug.Log("No item caught");
            return;
        }
        
        // Scoring 
        Score.ScorePoints(caughtItem.GetValueCurrency());
        
        // Score sound 
        if (caughtItem.IsRock()) // Wrong sound if rock
        {
            AudioSource.PlayClipAtPoint(caughtRock, caughtItem.transform.position);
        }
        else // else, money sound
        { 
            AudioSource.PlayClipAtPoint(moneyScore, caughtItem.transform.position);
 
        }

        // Destroy
        Destroy(caughtItem.gameObject);
        caughtItem = null;
    }
}
