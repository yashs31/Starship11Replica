using UnityEngine;

public class FuelCollectable : CollectableBase
{
    [SerializeField] private FuelEventChannelSO fuelChannel;
    [SerializeField] private float fuelAmount = 50f;

    protected override bool OnInteractProcessed(GameObject interactor)
    {
        fuelChannel.TryRefill(fuelAmount);
        return true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
