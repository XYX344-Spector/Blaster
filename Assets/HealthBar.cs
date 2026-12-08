using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health HealthComponent;
    [SerializeField] private Slider healthSlider;

   

    private void OnEnable() => HealthComponent.OnHealthChanged += HandleHealthChanged;
    private void OnDisable() => HealthComponent.OnHealthChanged -= HandleHealthChanged;


    private void HandleHealthChanged(float CurrentHealth){

        healthSlider.value =  CurrentHealth;
    }

}
   
