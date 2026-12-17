using System;
using UnityEngine;

public class Hurtbox : MonoBehaviour
{  public ObjectPool objectPool;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   public event Action OnBulletHit;
    
    private string bulletTag = "Donut"; // Tag for the bullet objects

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(bulletTag))
        {
            OnBulletHit?.Invoke();
            objectPool.ReturnObject(other.gameObject);
        }
    }
     
    // Update is called once per frame
    void Update()
    {
        
    }
}
