using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private int MaxHealth = 100;
    private int currentHealth;

    [SerializeField] private AudioClip audioClip;
    private AudioSource audioSource;


    void Start(){
        currentHealth = MaxHealth;
        audioSource = GetComponent<AudioSource>();
    }

    
    void Update(){
        if (currentHealth <= 0){
            AudioSource.PlayClipAtPoint(audioClip, new Vector3(5, 1, 2));
            audioSource.pitch = Random.Range(0.60f, 1.05f);
            

        Destroy(gameObject);
        
        }
    }

    public void TakeDamage(int amount){
        currentHealth = Mathf.Max(0, currentHealth - amount);
    }
}
