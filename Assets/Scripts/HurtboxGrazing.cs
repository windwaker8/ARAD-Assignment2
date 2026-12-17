using UnityEngine;

public class HurtboxGrazing : MonoBehaviour
{   
    public AudioSource grazeSound;
    public AudioClip grazeClip;

    public void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Donut"))
        {
            return;
        }

        

        grazeSound.PlayOneShot(grazeClip);
    }
}
