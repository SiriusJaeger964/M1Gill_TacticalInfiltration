using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private bool isOpen;

    [SerializeField] private bool _isLoked;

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
        if (_isLoked && interactor.GetComponent<Inventory>()._haveKey)
        {
            return true;
        }

        return !_isLoked;
    }

    public void Interact(GameObject interactor)
    {
        isOpen = !isOpen;
        animator.SetBool("IsOpen", isOpen);

    }
}
