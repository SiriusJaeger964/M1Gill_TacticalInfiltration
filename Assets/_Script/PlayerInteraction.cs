using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float rayDistance = 2f;


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {

            if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hitInfo, rayDistance))
            {

                if (hitInfo.collider.TryGetComponent(out IInteractable interactable))
                {


                    if (interactable.CanInteract(gameObject))
                    {

                        interactable.Interact(gameObject);
                    }
                }
            }
        }

        
    }

}
