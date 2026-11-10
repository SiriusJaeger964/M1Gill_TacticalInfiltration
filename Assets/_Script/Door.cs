using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private bool isOpen;
    [SerializeField] private Animator animator;

    private void Awake()
    {
        if (animator == null)
        {
            animator = transform.parent.GetComponent<Animator>();
        }
    }

    public bool CanInteract(GameObject interactor)
    {
        return true;
    }

    public void Interact(GameObject interactor)
    {
        isOpen = !isOpen;
        animator.SetBool("IsOpen", isOpen);

    }
}
