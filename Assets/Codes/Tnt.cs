using UnityEngine;

public class Tnt : MonoBehaviour {
    
    //
    public float explosionRadius = 5;
    public LayerMask affectedLayers;
    public GameObject ExplosionPrefab;
    
    
    private bool hasExploded = false;
    
    // Field for initiation
    private SpriteRenderer boxSpriteRenderer;
    
    /// <summary>
    /// Initiate fields
    /// </summary>
    internal void Start()
    {
        boxSpriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// Destroy box
    /// </summary>
    /// <param name="colliderNearbyGameObject"></param>
    public void Destruct(GameObject colliderNearbyGameObject)
    {
        Destroy(gameObject);
    }
    
    /// <summary>
    ///  Called by the Claw when this TNT is caught
    /// </summary>
    public void Boom()
    {
        if (hasExploded) { return; }
        
        hasExploded = true;

        boxSpriteRenderer.enabled = false; // Hide right away
        
        // Get colliders within certain radius
        Collider2D[] colliderWithinRadius = Physics2D.OverlapCircleAll(transform.position, explosionRadius, affectedLayers);
        
        foreach  (Collider2D colliderNearby in colliderWithinRadius)
        {
            // No chained reaction, so skip any TNT
            if (colliderNearby.GetComponent<Tnt>() != null || gameObject == colliderNearby.gameObject) 
            {
                continue;
            }
            else
            {
                Destroy(colliderNearby.gameObject);
            }
            
        }
        // Instantiate explosionPrefab at transform.position. Then destroy
        Destroy(Instantiate(ExplosionPrefab, transform.position, Quaternion.identity),0.3f);
       
        // Destroy TNT
        Destroy(gameObject);
    }
    

    // Shows the blast radius in the Scene view when the TNT is selected
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}