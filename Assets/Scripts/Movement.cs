using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;
    [SerializeField] float thrustStrength= 100f;
    [SerializeField] float rotationStrength = 100f;
    [SerializeField] AudioClip mainEngine;
    [SerializeField] ParticleSystem mainEngineParticles;
    [SerializeField] ParticleSystem leftThrustParticles;
    [SerializeField] ParticleSystem rightThrustParticles;

    Rigidbody rb;
    AudioSource au;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        au = GetComponent<AudioSource>();
    }
    private void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();

    }
    private void FixedUpdate() 
    {
        ProcessThrust();
        ProcessRotation();

    }
    private void ProcessThrust() {
        
    
    
        if (thrust.IsPressed())
        {
            rb.AddRelativeForce(Vector3.up * thrustStrength * Time.deltaTime);
            if (!au.isPlaying)
            {
                au.PlayOneShot(mainEngine);
            }
            if (!mainEngineParticles.isPlaying)
            {
                mainEngineParticles.Play();
            }
            
            
        }
        else
        {
            au.Stop();
            mainEngineParticles.Stop();
        }
    }
  

    private void ProcessRotation()
    {
        float rotationInput = rotation.ReadValue<float>();
        if (rotationInput < 0)
        {
            if (!leftThrustParticles.isPlaying)
            {
                rightThrustParticles.Stop();
                leftThrustParticles.Play();
            }
            rb.freezeRotation = true; // freezing rotation so we can manually rotate
            transform.Rotate(Vector3.forward* rotationStrength * Time.deltaTime);
            rb.freezeRotation = false; // unfreezing rotation so physics system can take over
        }
        else
        if (rotationInput > 0)
        {
            if (!rightThrustParticles.isPlaying)
            {
                leftThrustParticles.Stop();
                rightThrustParticles.Play();
            }
            rb.freezeRotation = true; // freezing rotation so we can manually rotate
            transform.Rotate(Vector3.back * rotationStrength * Time.deltaTime);
            rb.freezeRotation = false; // unfreezing rotation so physics system can take over
            
        }
        else
        {
            leftThrustParticles.Stop();
            rightThrustParticles.Stop();
        }
        
    }
     

   
      
}
        
    

