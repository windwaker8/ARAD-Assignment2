using UnityEngine;

public class ButtonLogic : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject joystickPrefab;
    [SerializeField] private GameObject donutShooterPrefab;

    private Canvas difficultyCanvas;
    private bool gameStarted;

    private void Awake()
    {
        difficultyCanvas = GetComponentInChildren<Canvas>(true);
    }

    public void ButtonCheck()
    {
        if (gameStarted) return;

        if (playerPrefab == null || joystickPrefab == null || donutShooterPrefab == null ||
            difficultyCanvas == null)
        {
            Debug.LogError("Assign the player, joystick, and donut shooter prefabs, and ensure the difficulty UI has a Canvas.", this);
            return;
        }

        if (!donutShooterPrefab.TryGetComponent<ObjectPool>(out _))
        {
            Debug.LogError("The donut shooter prefab requires an ObjectPool component.", this);
            return;
        }

        GameObject joystick = Instantiate(joystickPrefab);
        GameObject player = Instantiate(playerPrefab, transform.position, transform.rotation);
        Vector3 shooterPosition = player.transform.position;
        shooterPosition.y = 3f;

        GameObject donutShooter = Instantiate(
            donutShooterPrefab,
            shooterPosition,
            donutShooterPrefab.transform.rotation);
        if (!donutShooter.TryGetComponent<ObjectPool>(out ObjectPool objectPool))
        {
            Destroy(donutShooter);
            Destroy(player);
            Destroy(joystick);
            Debug.LogError("The instantiated donut shooter requires an ObjectPool component.", this);
            return;
        }

        foreach (Hurtbox hurtbox in player.GetComponentsInChildren<Hurtbox>(true))
        {
            hurtbox.objectPool = objectPool;
        }

        difficultyCanvas.gameObject.SetActive(false);

        gameStarted = true;
    }
}