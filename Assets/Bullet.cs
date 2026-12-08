using UnityEngine;
using UnityEngine.InputSystem;


public class Bullet : MonoBehaviour
{
    [SerializeField] private Transform FirePoint;
    [SerializeField] private float ShootForce;
    [SerializeField] private GameObject BulletPrefab;

    [SerializeField] private bool IsSemiAuto = false;

    [SerializeField] private float ShootDelay = 0.3f;
    private float nextShootTime;

    private InputAction shootAction;

    [SerializeField] private AudioClip audioClip;
    private AudioSource audioSource;

    


    private void Start(){
    shootAction = InputSystem.actions.FindAction("Attack");
    shootAction.started += OnAttackButtonPressed;

    audioSource = GetComponent<AudioSource>();
    }

    private void OnAttackButtonPressed(InputAction.CallbackContext _){
        
        if (IsSemiAuto)
            Shoot();
            Debug.Log("SemiAuto false found");
        

    }

    private void Update(){
        if (!IsSemiAuto && shootAction.IsPressed())
        Shoot();

        
    }

    private void Shoot(){

        if (Time.time < nextShootTime) return;
        nextShootTime = Time.time + ShootDelay;

        audioSource.pitch = Random.Range(0.60f, 1.05f);
        audioSource.PlayOneShot(audioClip);

        

        GameObject newBullet = Instantiate(BulletPrefab, FirePoint.position, FirePoint.rotation);
        
        if (newBullet.TryGetComponent(out Rigidbody rb)){
             rb.AddForce(ShootForce * FirePoint.forward * Time.fixedDeltaTime, ForceMode.Impulse);
             Debug.Log("Rigidbody found");

             }
        }


    private void OnDestroy(){
        shootAction.started -= OnAttackButtonPressed;
    }
}
