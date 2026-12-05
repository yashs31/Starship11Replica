using System.Collections.Generic;
using UnityEngine;

public class FuelUI : MonoBehaviour
{
    [SerializeField] private FuelSystem fuelSystem;
    [SerializeField] private FuelTankUI tankPrefab;

    private readonly List<FuelTankUI> spawnedTanks = new();

    private void OnEnable()
    {
        fuelSystem.OnTankChanged += UpdateTank;
    }

    private void Start()
    {
        BuildTanks();
    }

    private void OnDisable()
    {
        fuelSystem.OnTankChanged -= UpdateTank;
    }

    public void BuildTanks()
    {
        foreach (FuelTankUI tank in spawnedTanks)
            Destroy(tank.gameObject);
        spawnedTanks.Clear();

        for (int i = 0; i < fuelSystem.TankCount; i++)
        {
            FuelTankUI tank = Instantiate(tankPrefab, transform);
            tank.SetFill(fuelSystem.GetCurrentTankCapacity(i));
            spawnedTanks.Add(tank);
        }
    }

    private void UpdateTank(int index, float fillPercentage)
    {
        if (index >= 0 && index < spawnedTanks.Count)
            spawnedTanks[index].SetFill(fillPercentage);
    }
}
