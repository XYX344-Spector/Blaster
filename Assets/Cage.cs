using UnityEngine;

public class Cage : MonoBehaviour
{
    [SerializeField] private float CageDamage;

    void OnTriggerEnter (Collider other){
        var HealthComponent = other.GetComponent<Health>();

        if (HealthComponent != null && other.CompareTag ("Player")){
            HealthComponent.TakeDamage(CageDamage);
        }
           
    }
   
}
