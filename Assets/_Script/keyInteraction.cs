using UnityEngine;

public class key : MonoBehaviour, IInteractable
{
    public bool CanInteract(GameObject interactor)
    {
        return true;
    }

    public void Interact(GameObject interactor)
    {
        interactor.GetComponent<Inventory>()._haveKey = true;
        gameObject.SetActive(false);
    }


}
