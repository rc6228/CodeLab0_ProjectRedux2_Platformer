using Unity.VisualScripting;
using UnityEngine;

public class MajimaStomp : MonoBehaviour
{
    public FlashImage imageSmoochie;
   private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Weak Point")
        {
            if (imageSmoochie, != null)
            {
                imageSmoochie.TriggerImage();
            }

            Destroy(collision.gameObject);
        }
    }
}