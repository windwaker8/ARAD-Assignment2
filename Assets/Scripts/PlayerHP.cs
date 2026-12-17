using UnityEngine;

public class PlayerHP : MonoBehaviour
{
    [SerializeField] private Hurtbox hurtbox;
    [SerializeField] private int maxHP = 3;
    [SerializeField] public AudioSource hurtSound;
    [SerializeField] public AudioClip hurtClip;
    private int currentHP;


    private void Awake()
    {
        if (hurtbox == null)
            hurtbox = GetComponentInChildren<Hurtbox>();
    }

    void OnEnable()
    {
        currentHP = maxHP;
        if (hurtbox!= null)
        {
            hurtbox.OnBulletHit += HandleBulletHit;
        }
        else
        {
            Debug.LogError("Hurtbox reference is missing in PlayerHP script.", this);
        }
    }
    void OnDisable()
    {
        if (hurtbox != null)
        {
            hurtbox.OnBulletHit -= HandleBulletHit;
        }
    }

    private void HandleBulletHit()
    {   hurtSound.PlayOneShot(hurtClip);
        currentHP--;
        if (currentHP <= 0)
        {
            
            Destroy(gameObject); // Example: Destroy the player object
        }
        
    }
}
