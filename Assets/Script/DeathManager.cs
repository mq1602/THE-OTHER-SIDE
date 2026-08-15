using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class DeathManager : MonoBehaviour
{
    private DeathCause currentCause;
    public static DeathManager Instance;

    [Header("Player")]
    public GameObject player;
    public Transform respawnPoint;

    [Header("UI")]
    public Image blackScreen;
    public TMP_Text dialogueText;
    public TMP_Text loopText;

    [Header("Settings")]
    public float fadeTime = 0.5f;
    public float dialogueTime = 2f;

    private int loopUsed = 0;
    private bool isDying = false;

    void Awake()
    {
        Instance = this;

        blackScreen.color = new Color(0, 0, 0, 0);
        dialogueText.gameObject.SetActive(false);

        UpdateLoopText();
    }

    public void Die(DeathCause cause)
{
    if (isDying) return;

    currentCause = cause;
    isDying = true;

    StartCoroutine(DeathSequence());
}
    public void Die()
{
    Die(DeathCause.Obstacles);
}

    IEnumerator DeathSequence()
    {
        // 1. Fade màn hình thành màu đen
        yield return StartCoroutine(FadeToBlack());

        // 2. Hiện dialogue
        dialogueText.text = GetDialogue();
        dialogueText.gameObject.SetActive(true);

        yield return new WaitForSeconds(dialogueTime);

        // 3. Ẩn dialogue
        dialogueText.gameObject.SetActive(false);

        // 4. Tăng Loop Used
        loopUsed++;
        UpdateLoopText();

        // 5. Hồi sinh Player
        player.transform.position = respawnPoint.position;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
            {
                 rb.linearVelocity = Vector2.zero;
            }

        // 6. Hồi đầy HP
        PlayerHealth health = player.GetComponent<PlayerHealth>();

        if (health != null)
        {
            health.currentHealth = health.maxHealth;
            health.SendMessage("UpdateHealthBar");
        }
        //  7. Unlock skills

        PlayerSkills skills = player.GetComponent<PlayerSkills>();

if (skills != null && currentCause == DeathCause.Obstacles)
{
    skills.UnlockJump();
}

if (skills != null && currentCause == DeathCause.Enemy)
{
    skills.UnlockAttack();
}
        // 7. Fade màn hình trở lại
        yield return StartCoroutine(FadeFromBlack());

        isDying = false;
    }

    IEnumerator FadeToBlack()
    {
        float time = 0;

        while (time < fadeTime)
        {
            time += Time.deltaTime;

            float alpha = time / fadeTime;

            blackScreen.color = new Color(0, 0, 0, alpha);

            yield return null;
        }
    }

    IEnumerator FadeFromBlack()
    {
        float time = 0;

        while (time < fadeTime)
        {
            time += Time.deltaTime;

            float alpha = 1 - (time / fadeTime);

            blackScreen.color = new Color(0, 0, 0, alpha);

            yield return null;
        }
    }

    void UpdateLoopText()
    {
        loopText.text = "LOOP USED: " + loopUsed;
    }

    string GetDialogue()
{
    switch (loopUsed)
    {   
       
        case 0:
            return "...";

        case 1:
            return "Back already?";

        case 2:
            return "You fell again. You still don't understand.";

        case 4:
            return "You really thought that would work?";

        case 5:
            return "You're learning. Slowly. But you're still repeating the same mistakes.";

        case 6:
            return "How many times are you going to do this?";

        case 7:
            return "You keep moving forward, but you never change.";

        case 8:
            return "Every failure brings you back here. And yet you keep trying.";

        case 9:
            return "Do you even remember why you started?";

        case 10:
            return "Ten times. And you're still trapped in the same cycle. Hahaha.";

        case 11:
            return "You call this progress? I call it repetition.";

        case 12:
            return "I've watched you make the same mistake twelve times.";

        case 13:
            return "Maybe the problem isn't the world around you.";

        case 14:
            return "Maybe the thing holding you back is standing right there.";

        case 15:
            return "Halfway there. But you haven't understood anything yet.";

        case 16:
            return "You keep blaming the obstacles. The enemies. The world.";

        case 17:
            return "But every path you take was chosen by you.";

        case 18:
            return "You could stop. You know that, don't you?";

        case 19:
            return "And yet here you are again.";

        case 20:
            return "Twenty times. How long do you intend to keep running in circles?";

        case 21:
            return "The world hasn't changed. You have.";

        case 22:
            return "Every death taught you something. But did you actually learn?";

        case 23:
            return "You have everything you need now. So why are you still losing?";

        case 24:
            return "The path is open. The skills are yours. What's left to blame?";

        case 25:
            return "You are getting closer. I can feel it.";

        case 26:
            return "But getting closer isn't the same as escaping.";

        case 27:
            return "You've broken through every obstacle except one.";

        case 28:
            return "You already know what that obstacle is.";

        case 29:
            return "One more mistake. One more loop. Or perhaps...";

        case 30:
            return "This time, don't come back.";

        default:
            return "You keep coming back?";
    }
}
    public void ResetGame()
{
    Debug.Log("RESET GAME!");

    Time.timeScale = 1f;

    UnityEngine.SceneManagement.SceneManager.LoadScene(
        UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
    );
}
public int GetLoopUsed()
{
    return loopUsed;
}
}