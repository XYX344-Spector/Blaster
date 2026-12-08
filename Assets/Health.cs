using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float MaxHealth;
    private float CurrentHealth;

    public Action<float> OnHealthChanged;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        
        CurrentHealth =  MaxHealth;
        OnHealthChanged?.Invoke(CurrentHealth);
    }

    public void TakeDamage (float damage){
        CurrentHealth -= damage;
        OnHealthChanged?.Invoke(CurrentHealth);

        if (CurrentHealth <= 0){
            Destroy (gameObject);
        }
    }

}
