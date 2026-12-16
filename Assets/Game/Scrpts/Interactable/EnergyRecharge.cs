using System.Collections;
using UnityEngine;

public class EnergyRecharge : MonoBehaviour, IInteractable
{
    private PlayerEnergy _playerEnergy;
    [SerializeField] private float energyAmount;

    public void Interact(GameObject interactor)
    {
        _playerEnergy.AddEnergy(energyAmount);
        Destroy(gameObject);
    }

    public void Init(PlayerEnergy playerEnergy)
    {
        _playerEnergy = playerEnergy;
    }
}
