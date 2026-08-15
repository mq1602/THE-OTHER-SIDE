using UnityEngine;

public class PlayerSkills : MonoBehaviour
{
    public bool canJump = false;
    public bool canAttack = false;

    public void UnlockJump()
    {
        canJump = true;
        Debug.Log("JUMP UNLOCKED!");
    }

    public void UnlockAttack()
    {
        canAttack = true;
        Debug.Log("ATTACK UNLOCKED!");
    }
}