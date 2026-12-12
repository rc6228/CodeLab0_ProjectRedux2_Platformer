using Unity.VisualScripting;
using UnityEngine;

public class MajimaStomp : MonoBehaviour
{
   private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Weak Point")
        {
            Destroy(collision.gameObject);
        }
    }
}