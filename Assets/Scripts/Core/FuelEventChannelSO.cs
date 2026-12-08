using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Events/Fuel Event Channel")]
public class FuelEventChannelSO : ScriptableObject
{
    public event Action<int> OnInitialized;
    public event Action<int, float> OnTankChanged;
    public event Action<float> OnRefillRequested;
    public float[] LatestFills { get; private set; }
    public int TankCount => LatestFills?.Length ?? 0;

    public void Initialize(int tankCount)
    {
        LatestFills = new float[tankCount];
        for (int i = 0; i < tankCount; i++)
            LatestFills[i] = 1f;

        OnInitialized?.Invoke(tankCount);
    }
    public void ReportTankChanged(int index, float normalizedFill)
    {
        if (LatestFills != null && index >= 0 && index < LatestFills.Length)
            LatestFills[index] = normalizedFill;

        OnTankChanged?.Invoke(index, normalizedFill);
    }
    public void TryRefill(float amount) => OnRefillRequested?.Invoke(amount);
}
