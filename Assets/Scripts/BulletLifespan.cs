using UnityEngine;


public class BulletLifespan : MonoBehaviour
{   public float Lifespan =5f;
    private float interval;
    private ObjectPool objectPool;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        objectPool = FindFirstObjectByType<ObjectPool>();
    }

    // Update is called once per frame
    void Update()
    {
        interval += Time.deltaTime;
        if (interval >= Lifespan)
        {
            objectPool.ReturnObject(gameObject); 
            interval = 0f;
        }
    }
}
