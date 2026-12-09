using UnityEngine;

public abstract class CollectableBase : MonoBehaviour,IInteractable
{
    [SerializeField] private bool rotate = false;
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0f, 90f, 0f);

    protected virtual void Awake()
    {
       
    }

    protected virtual void Update()
    {
        if (!rotate) return;
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
    public void Interact(GameObject interactor)
    {
        if (OnInteractProcessed(interactor))
            gameObject.SetActive(false); // Pool-friendly
    }

    protected abstract bool OnInteractProcessed(GameObject interactor);
}
