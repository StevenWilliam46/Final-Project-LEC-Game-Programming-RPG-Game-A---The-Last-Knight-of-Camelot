using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
   public Animator animator;
   public float cooldown = 2; // Cooldown time between attacks
   private float timer;

   private void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime; // Decrease the timer by the time passed since the last frame
        } 
    }

   public void Attack()
   {
    if(timer <= 0)
        {
           animator.SetBool("IsAttacking", true);
           timer = cooldown;
        }
   }

   public void FinishAttacking()
    {
      animator.SetBool("IsAttacking", false);

    }
}