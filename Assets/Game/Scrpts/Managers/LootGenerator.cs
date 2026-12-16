using System;
using UnityEngine;

[Serializable]
public class SpawnPoint
{
    public Transform spawnPoint;
    public int spawnChance;
    public bool isBlocked;
}
public class LootGenerator : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private PlayerEnergy playerEnergy;
    [SerializeField] private GameObject[] lootbar;
    [SerializeField] private SpawnPoint[] spawnpoints;

    private void Awake()
    {
        Bootstrap();
    }

    public void Bootstrap()
    {
        foreach (SpawnPoint spawnPoint in spawnpoints)
        {
            if (!spawnPoint.isBlocked)
            {
                spawnPoint.isBlocked = true;
                int randNum = UnityEngine.Random.Range(0, 100);
                if (spawnPoint.spawnChance >= randNum)
                {
                    GameObject selectedItem = lootbar[UnityEngine.Random.Range(0, lootbar.Length)];
                    if (selectedItem != null)
                    {
                        GameObject spawnedItem = Instantiate(selectedItem, spawnPoint.spawnPoint.position, spawnPoint.spawnPoint.rotation);

                        if (spawnedItem.GetComponent<CollectableTrash>() != null)
                        {
                            CollectableTrash ct = spawnedItem.GetComponent<CollectableTrash>();
                            ct.Init(inventory);
                        }

                        if (spawnedItem.GetComponent<EnergyRecharge>() != null)
                        {
                            EnergyRecharge ec = spawnedItem.GetComponent<EnergyRecharge>();
                            ec.Init(playerEnergy);
                        }
                    }
                }
                
            }
        }
    }
}
