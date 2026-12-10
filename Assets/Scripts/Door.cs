using UnityEngine;

public class Door : MonoBehaviour
{
    public Animator animator = null;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(" Player Entered. " );
        animator.GetComponent<Gamekit2D.HubDoor>().enabled = false;
        animator.Play("DoorClosing" );
    }
}
