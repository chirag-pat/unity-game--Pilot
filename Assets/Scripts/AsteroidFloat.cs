using UnityEngine;

public class AsteroidFloat : MonoBehaviour
{
    [Header("Float Movement")]
    public float floatSpeed = 2f;
    public float floatRange = 5f; // How far it moves from starting position
    
    [Header("Drift Settings")]
    public Vector3 driftDirection = new Vector3(1f, 0f, 0.5f); // X and Z drift
    public float driftSpeed = 1f;
    
    [Header("Rotation")]
    public bool enableRotation = true;
    public Vector3 rotationSpeed = new Vector3(10f, 20f, 15f); // Random tumble
    
    [Header("Float Pattern")]
    public bool usePerlinNoise = true; // Smooth organic movement
    public float noiseScale = 0.5f;
    
    private Vector3 startPosition;
    private float timeOffset;
    
    void Start()
    {
        startPosition = transform.position;
        
        // Random time offset so asteroids don't move in sync
        timeOffset = Random.Range(0f, 1000f);
    }
    
    void Update()
    {
        FloatMovement();
        
        if (enableRotation)
        {
            RotateAsteroid();
        }
    }
    
    void FloatMovement()
    {
        Vector3 newPosition;
        
        if (usePerlinNoise)
        {
            // Smooth, organic floating using Perlin noise
            float noiseX = Mathf.PerlinNoise((Time.time + timeOffset) * noiseScale, 0f) * 2f - 1f;
            float noiseZ = Mathf.PerlinNoise(0f, (Time.time + timeOffset) * noiseScale) * 2f - 1f;
            
            Vector3 floatOffset = new Vector3(noiseX * floatRange, 0f, noiseZ * floatRange);
            
            // Add constant drift
            Vector3 drift = new Vector3(driftDirection.x, 0f, driftDirection.z) * driftSpeed * Time.time;
            
            newPosition = startPosition + floatOffset + drift;
        }
        else
        {
            // Simple sine wave floating
            float offsetX = Mathf.Sin((Time.time + timeOffset) * floatSpeed) * floatRange;
            float offsetZ = Mathf.Cos((Time.time + timeOffset) * floatSpeed * 0.7f) * floatRange;
            
            // Add drift
            Vector3 drift = new Vector3(driftDirection.x, 0f, driftDirection.z) * driftSpeed * Time.time;
            
            newPosition = startPosition + new Vector3(offsetX, 0f, offsetZ) + drift;
        }
        
        transform.position = newPosition;
    }
    
    void RotateAsteroid()
    {
        // Constant tumbling rotation
        transform.Rotate(rotationSpeed * Time.deltaTime, Space.Self);
    }
}