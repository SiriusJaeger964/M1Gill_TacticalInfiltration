using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float rayDistance = 2f;


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("1");
            if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hitInfo, rayDistance))
            {
                Debug.Log("2");
                if (hitInfo.collider.TryGetComponent(out IInteractable interactable))
                {

                    Debug.Log("3");
                    if (interactable.CanInteract(gameObject))
                    {
                        Debug.Log("4");
                        interactable.Interact(gameObject);
                    }
                }
            }
        }

        
    }

}
