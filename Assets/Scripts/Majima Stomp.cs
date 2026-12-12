using Unity.VisualScripting;
using UnityEngine;

public class MajimaStomp : MonoBehaviour
{
    public FlashImage imageSmoochie;
    public AudioSource audioSource;
    public AudioClip soundClip;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == ("Weak Point"))
        {
            if (imageSmoochie != null)
            {
                imageSmoochie.TriggerImage();
                audioSource.PlayOneShot(soundClip);
            }
            
            Destroy(collision.gameObject);
        }
    }
}