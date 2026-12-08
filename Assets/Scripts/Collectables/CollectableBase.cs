using UnityEngine;

public abstract class CollectableBase : MonoBehaviour,IInteractable
{
    protected virtual void Awake()
    {
       
    }
    public void Interact(GameObject interactor)
    {
        if (OnInteractProcessed(interactor))
            gameObject.SetActive(false); // Pool-friendly
    }

    protected abstract bool OnInteractProcessed(GameObject interactor);
}
