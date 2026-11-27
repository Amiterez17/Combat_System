using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    // Spawning
    public EnemyController[] enemyPrefabs;
    public Transform spawnPoint;
    public PlayerController player;

    // UI
    public TMP_Text endGameText;
    public string winMessage = "You Won";
    public string loseMessage = "You Lose";

    private bool isGameOver = false;

    private void Start()
    {
        if (endGameText != null)
        {
            endGameText.gameObject.SetActive(false);
        }

        SpawnRandomEnemy();
    }

    private void SpawnRandomEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0 || spawnPoint == null)
        {
            Debug.LogError("GameManager: Missing enemyPrefabs or spawnPoint reference!");
            return;
        }
        if (player == null)
        {
            Debug.LogError("GameManager: Missing player reference - the enemy won't know who to chase!");
            return;
        }

        // Randomly choose one of the enemy types (Normal / Strong)
        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        EnemyController spawnedEnemy = Instantiate(enemyPrefabs[randomIndex], spawnPoint.position, Quaternion.identity);
        spawnedEnemy.Initialize(player, this);
    }

    public void OnEnemyDied()
    {
        if (isGameOver) return;
        ShowEndGameMessage(winMessage);
    }

    public void OnPlayerDied()
    {
        if (isGameOver) return;
        ShowEndGameMessage(loseMessage);
    }

    private void ShowEndGameMessage(string message)
    {
        isGameOver = true;
        if (endGameText != null)
        {
            endGameText.text = message;
            endGameText.gameObject.SetActive(true);
        }
    }
}
