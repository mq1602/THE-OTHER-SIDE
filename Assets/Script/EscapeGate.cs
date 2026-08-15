using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class EscapeGate : MonoBehaviour
{
    public bool gateUnlocked = false;

    [Header("Win UI")]
    public GameObject winScreen;
    public TMP_Text loopResultText;

    [Header("Bat Spawn")]
    public GameObject bat;
    public Transform batSpawnPoint;

    public int batsPerWave = 3;
    public float waveInterval = 3f;
    public float batSpawnRadius = 1.5f;

    private bool spawningBats = false;

private void OnTriggerEnter2D(Collider2D other)
{
    if (!other.CompareTag("Player"))
        return;

    Debug.Log("PLAYER ESCAPED!");

    // Dừng spawn Bat khi Player thoát
    StopBatSpawn();

    // Hiện Win Screen
    WinGame();
}

    public void UnlockGate()
    {
        gateUnlocked = true;

        Debug.Log("ESCAPE GATE UNLOCKED!");

        // Bắt đầu spawn Bat
        if (!spawningBats)
        {
            spawningBats = true;
            StartCoroutine(SpawnBatWaves());
        }
    }

    IEnumerator SpawnBatWaves()
    {
        while (spawningBats)
        {
            // Spawn một wave
            for (int i = 0; i < batsPerWave; i++)
            {
                Vector2 randomOffset =
                    Random.insideUnitCircle * batSpawnRadius;

                Vector3 spawnPosition =
                    batSpawnPoint.position +
                    new Vector3(
                        randomOffset.x,
                        randomOffset.y,
                        0
                    );

                Instantiate(
                    bat,
                    spawnPosition,
                    Quaternion.identity
                );
            }

            Debug.Log("BAT WAVE SPAWNED: " + batsPerWave);

            // Chờ trước wave tiếp theo
            yield return new WaitForSeconds(waveInterval);
        }
    }

    public void StopBatSpawn()
    {
        spawningBats = false;
    }

    void WinGame()
{
    Time.timeScale = 0f;

    if (winScreen == null)
    {
        Debug.LogError("WIN SCREEN IS NULL!");
        return;
    }

    if (loopResultText == null)
    {
        Debug.LogError("LOOP RESULT TEXT IS NULL!");
        return;
    }

    if (DeathManager.Instance == null)
    {
        Debug.LogError("DEATH MANAGER IS NULL!");
        return;
    }

    winScreen.SetActive(true);

    loopResultText.text =
        "LOOP USED: " + DeathManager.Instance.GetLoopUsed();
}

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}