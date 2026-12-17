using UnityEngine;
using UnityEngine.UI;

public class PlayerEnergy : MonoBehaviour
{
    [SerializeField] private Slider energySlider;
    [SerializeField] private float startEnergyAmount;
    [SerializeField] private float maxEnergyAmount;
    private float _currentEnergy;

    private void Awake()
    {
        Bootstrap();
    }

    public void Bootstrap()
    {
        _currentEnergy = startEnergyAmount;
    }
    
    private void Update()
    {
        _currentEnergy = Mathf.Max(0f, _currentEnergy - Time.deltaTime);
        energySlider.value = _currentEnergy / maxEnergyAmount;

        if (_currentEnergy <= 0f)
        {
            enabled = false;
            GetComponent<RoundFailure>().LoseRound();
        }
    }
    
    public void AddEnergy(float amount)
    {
        if (_currentEnergy + amount >= maxEnergyAmount)
        {
            _currentEnergy = maxEnergyAmount;
        }
        else
        {
            _currentEnergy += amount;
        }
    }
} 
