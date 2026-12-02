using UnityEngine;

public class DynamicCameras : MonoBehaviour
{
    [Header("Cameras")] 
    [SerializeField] private GameObject camA;
    [SerializeField] GameObject camB;
    
    
    
    private void OnTriggerEnter(Collider other)
    {
        switch (other.tag)
        {
            case "triggerCam":
                camB.SetActive(true);
                break;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        switch (other.tag)
        {
            case "triggerCam":
                camB.SetActive(false);
                break;
        }
    }

    private void LookingAtDirection()
    {
        if (Input.GetButtonDown("Fire2"))
        {
            camA.transform.position = view.position;
        }
    }

}

    
