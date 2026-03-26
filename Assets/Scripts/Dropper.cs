using UnityEngine;

public class Dropper : MonoBehaviour
{
        [SerializeField] float waitTime = 1f;
        MeshRenderer myMeshRenderer;
        Rigidbody myRigidBody;
    void Start()
    {
        // Get the MeshRenderer and Rigidbody components attached to this GameObject
        myMeshRenderer = GetComponent<MeshRenderer>();
        myRigidBody = GetComponent<Rigidbody>();
        myMeshRenderer.enabled = false;
        myRigidBody.useGravity = false;
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Time.time > waitTime) 
        {
            // Enable the MeshRenderer and Rigidbody components after the wait time
            myMeshRenderer.enabled = true;
            myRigidBody.useGravity = true;
        }
    }
}
