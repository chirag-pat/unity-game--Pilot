using UnityEngine;

public class Magnet : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] float speed = 1.0f;
    [SerializeField] Transform player;
    [SerializeField] float destroyDistance = 0.5f; // Distance threshold for destruction
    
    [Header("Rotation Settings")]
    [SerializeField] bool rotateTowardsPlayer = true;
    [SerializeField] float rotationSpeed = 5f;
    [SerializeField] bool constantSpin = false;
    [SerializeField] Vector3 spinRotation = new Vector3(0f, 100f, 0f); // Degrees per second
    
    void Awake()
    {
        gameObject.SetActive(false);
    }
    
    void Start()
    {
        // Find player if not assigned
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
        }
    }

    void Update()
    {
        if (player == null) return;
        
        MoveToPlayer();
        HandleRotation();
        DestroyWhenReached();
    }
    
    void MoveToPlayer()
    {
        // Continuously update target position (tracks moving player)
        Vector3 playerPosition = player.position;
        transform.position = Vector3.MoveTowards(transform.position, playerPosition, Time.deltaTime * speed);
    }
    
    void HandleRotation()
    {
        if (rotateTowardsPlayer)
        {
            // Rotate to face the player
            Vector3 direction = (player.position - transform.position).normalized;
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(-direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            }
        }
        
        if (constantSpin)
        {
            // Add constant spinning rotation
            transform.Rotate(spinRotation * Time.deltaTime, Space.Self);
        }
    }
    
    void DestroyWhenReached()
    {
        // Use distance check instead of exact position comparison
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        
        if (distanceToPlayer <= destroyDistance)
        {
            Destroy(gameObject);
        }
    }

     void OnCollisionEnter(Collision other) 
    {
      // Destroy on any collision
      MissileDestroy();
    }

    void MissileDestroy()
    {
    Destroy(gameObject);
    }
}