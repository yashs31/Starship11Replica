using System.Collections.Generic;
using UnityEngine;

public class FuelUI : MonoBehaviour
{
    [SerializeField] private FuelEventChannelSO fuelChannel;
    [SerializeField] private FuelTankUI tankPrefab;

    private readonly List<FuelTankUI> spawnedTanks = new();

    private void OnEnable()
    {
        fuelChannel.OnInitialized += BuildTanks;
        fuelChannel.OnTankChanged += UpdateTank;

        if (fuelChannel.TankCount > 0)
            BuildTanks(fuelChannel.TankCount);
    }

    private void OnDisable()
    {
        fuelChannel.OnInitialized -= BuildTanks;
        fuelChannel.OnTankChanged -= UpdateTank;
    }

    private void BuildTanks(int count)
    {
        foreach (FuelTankUI tank in spawnedTanks)
            Destroy(tank.gameObject);
        spawnedTanks.Clear();

        for (int i = 0; i < count; i++)
        {
            FuelTankUI tank = Instantiate(tankPrefab, transform);
            tank.SetFill(fuelChannel.LatestFills[i]);
            spawnedTanks.Add(tank);
        }
    }

    private void UpdateTank(int index, float normalizedFill)
    {
        if (index >= 0 && index < spawnedTanks.Count)
            spawnedTanks[index].SetFill(normalizedFill);
    }
}