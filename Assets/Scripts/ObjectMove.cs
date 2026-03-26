using UnityEngine;

public class ObjectMove : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] float moveDistance = 3f; // How far it moves from center
    [SerializeField] float moveSpeed = 2f; // Speed of movement
    
    [Header("Direction")]
    [SerializeField] Vector3 moveAxis = Vector3.right; // Direction to move (X, Y, or Z)
    
    private Vector3 startPosition;
    
    void Start()
    {
        startPosition = transform.position;
    }
    
    void Update()
    {
        // Calculate offset using sine wave for smooth back-and-forth
        float offset = Mathf.Sin(Time.time * moveSpeed) * moveDistance;
        
        // Apply movement on the chosen axis
        transform.position = startPosition + moveAxis.normalized * offset;
    }
}