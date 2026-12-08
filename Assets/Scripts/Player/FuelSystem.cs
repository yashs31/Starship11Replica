using UnityEngine;
using System;
using UnityEngine.Events;
public class FuelSystem : MonoBehaviour
{
    [Header("Tanks")]
    [SerializeField] private int tankCount = 3;
    [SerializeField] private float capacityPerTank = 100f;

    [Header("Regeneration")]
    [SerializeField] private bool enableRegeneration = true;
    [SerializeField] private float regenDelay = 2f;   // X seconds after stopping thrust
    [SerializeField] private float regenRate = 25f;   // Units per second

    private float[] fuelTanks;
    private int activeTankIndex;
    private float timeSinceLastConsume;
    [SerializeField] private FuelEventChannelSO fuelChannel;
    Action NoFuelAvailable;
    public int TankCount => tankCount;
    public bool HasFuel => activeTankIndex < fuelTanks.Length && fuelTanks[activeTankIndex] > 0f;
    public bool IsFull => activeTankIndex == 0 && fuelTanks[0] >= capacityPerTank;

    private void OnEnable()
    {
        fuelChannel.OnRefillRequested += AddFuel;
    }
    private void OnDisable()
    {
        fuelChannel.OnRefillRequested -= AddFuel;
    }

    private void Awake()
    {
        fuelTanks = new float[tankCount];
        fuelChannel.Initialize(tankCount);
        RefillAll();
    }
    private void Update()
    {
        if (!enableRegeneration || IsFull)
            return;

        timeSinceLastConsume += Time.deltaTime;
        if (timeSinceLastConsume >= regenDelay)
            Regenerate(regenRate * Time.deltaTime);
    }
    public void RefillAll()
    {
        for (int i = 0; i < fuelTanks.Length; i++)
        {
            fuelTanks[i] = capacityPerTank;
            fuelChannel.ReportTankChanged(i, fuelTanks[i] / capacityPerTank);
        }
        activeTankIndex = 0;
        timeSinceLastConsume = 0f;
    }
    private void AddFuel(float amount)
    {
        if (!IsFull && amount > 0f)
            Regenerate(amount);
    }
    public bool TryConsume(float amount)
    {
        timeSinceLastConsume = 0f; // Stops regen & resets delay while thrusting

        if (!HasFuel)
            return false;

        float remaining = amount;

        while (remaining > 0f && activeTankIndex < fuelTanks.Length)
        {
            float drained = Mathf.Min(fuelTanks[activeTankIndex], remaining);
            fuelTanks[activeTankIndex] -= drained;
            remaining -= drained;
            fuelChannel.ReportTankChanged(activeTankIndex, fuelTanks[activeTankIndex] / capacityPerTank);

            if (fuelTanks[activeTankIndex] <= 0f)
                activeTankIndex++;
        }

        if (!HasFuel)
            NoFuelAvailable?.Invoke();

        return true;
    }

    private void Regenerate(float amount)
    {
        if (activeTankIndex >= fuelTanks.Length)
            activeTankIndex = fuelTanks.Length - 1;

        float remaining = amount;

        while (remaining > 0f && activeTankIndex >= 0)
        {
            float AvailableSpaceInTank = capacityPerTank - fuelTanks[activeTankIndex];
            float AmountToRefill = Mathf.Min(AvailableSpaceInTank, remaining);

            fuelTanks[activeTankIndex] += AmountToRefill;
            remaining -= AmountToRefill;
            fuelChannel.ReportTankChanged(activeTankIndex, fuelTanks[activeTankIndex] / capacityPerTank);

            if (fuelTanks[activeTankIndex] >= capacityPerTank && activeTankIndex > 0)
                activeTankIndex--;
            else if (fuelTanks[activeTankIndex] >= capacityPerTank)
                break;
        }
    }

    public float GetCurrentTankCapacity(int index) => fuelTanks[index] / capacityPerTank;
}
