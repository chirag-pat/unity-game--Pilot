using UnityEngine;

public class trigger : MonoBehaviour
{
    [SerializeField] GameObject Missile;
 

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Missile.SetActive(true);
            Destroy(gameObject);
        }
       
    }
}
