using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private Animator anim;
    private bool activated = false;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !activated)
        {
            activated = true;
            anim.SetTrigger("FlagOut");
        }
    }
}