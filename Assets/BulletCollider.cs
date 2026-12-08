using UnityEngine;

public class BulletCollider : MonoBehaviour
{
    private void Start(){
        Invoke(nameof(Impact), 5.0f);

    }
    private void OnTriggerEnter(Collider other){
        if (other.CompareTag("Player") || other.CompareTag("Bullet"))
        return;

        Destroy(gameObject);

        if (other.TryGetComponent(out Target target))
            target.TakeDamage(20);

            

        Impact();
    }

    private void Impact(){
        Destroy(gameObject);

    }
}
