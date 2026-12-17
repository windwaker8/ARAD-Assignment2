using UnityEngine;

public class DonutShooter : MonoBehaviour
{
    public float donutSpeed = 1f;
    
    private float shootInterval = 1f;
    private float shootTime;
    

    [SerializeField] private ObjectPool objectPool;
    private Transform player;

    private void Awake()
    {   
        if (objectPool == null)
            Debug.LogError("Assign an ObjectPool component to DonutShooter in the Inspector.", this);
    }

    public void ShootDonut()
    {
        if (objectPool == null) return;

        if (player == null)
        {
            PlayerController playerController = FindFirstObjectByType<PlayerController>();
            if (playerController == null)
            {
                Debug.LogError("No active PlayerController found to target.", this);
                return;
            }

            player = playerController.transform;
        }

        Vector3 direction = player.position - transform.position;
        direction.z = 0f;
        if (direction.sqrMagnitude <= Mathf.Epsilon) return;

        GameObject donut = objectPool.GetObject();
        if (donut == null) return;

        Rigidbody body = donut.GetComponent<Rigidbody>();
        if (body == null)
        {
            objectPool.ReturnObject(donut);
            Debug.LogError("The pooled donut prefab requires a Rigidbody.", donut);
            return;
        }

        donut.transform.SetPositionAndRotation(transform.position, transform.rotation);
        body.linearVelocity = direction.normalized * donutSpeed;
        body.angularVelocity = Vector3.zero;
        
    }

    void Update()
    {  
        shootTime += Time.deltaTime;
        if(shootTime >= shootInterval)
        {
            ShootDonut();
            shootTime = 0f;
        }
    }
}
