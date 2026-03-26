using UnityEngine;

public class spinner : MonoBehaviour
{
    [SerializeField] float xSpeed = 0f;
    [SerializeField] float ySpeed = 1f;
    [SerializeField] float zSpeed = 0f;
    void Start()
    {
        
    }

    
    void Update()
    {
        transform.Rotate(xSpeed, ySpeed, zSpeed);
    }
}
