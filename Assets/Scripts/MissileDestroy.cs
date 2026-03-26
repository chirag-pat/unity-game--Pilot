using UnityEngine;

public class MissileDestroy : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        
        Destroy(gameObject);
    }
    
    private void OnTriggerEnter(Collider other)
    {
        
        Destroy(gameObject);
    }
}