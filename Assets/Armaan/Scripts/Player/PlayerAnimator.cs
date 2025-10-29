using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    public Mover mover;
    public Sprinter sprinter;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>(); 
    }

    void Update()
    {
        if (sprinter.isSprinting) {
            animator.SetBool("Running", true);
        } else {
           animator.SetBool("Running", false); 
        }
        
        if (mover.isMoving) {
            animator.SetBool("Walking", true);
        } else {
            animator.SetBool("Walking", false);
        }
    }
}
