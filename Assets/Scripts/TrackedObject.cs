using UnityEngine;

public class TrackedObject : MonoBehaviour
{
    
    public Material interact_mat;
    public Material default_mat;
    
    public GameObject UI;
    
    private void Update()
    {
        
    }
    private void Start()
    {
        UI = Instantiate(UI);
        UI.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        UI.gameObject.SetActive(true);
        UI.gameObject.transform.position=transform.position;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("ar_obj"))
        {
            UI.gameObject.SetActive(false);

            
        }
    }
   
}
