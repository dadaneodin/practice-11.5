using UnityEngine;

public class KeyE : MonoBehaviour
{
    public Animator animator;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && animator != null)
        {
            animator.SetBool("ToOpen", true);
        }
    }
}

