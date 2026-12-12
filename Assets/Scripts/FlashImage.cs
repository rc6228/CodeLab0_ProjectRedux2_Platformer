using UnityEngine;
using System.Collections;

public class FlashImage : MonoBehaviour
{
   
    public GameObject popupImage; 
    private Coroutine displayCoroutine;
    
    public void TriggerImage()
    {
        if (displayCoroutine != null)
        {
            StopCoroutine(displayCoroutine);
        }

        displayCoroutine = StartCoroutine(ShowImageRoutine());
    }

    private IEnumerator ShowImageRoutine()
    {
        popupImage.SetActive(true);
        yield return new WaitForSeconds(1f); 
        popupImage.SetActive(false);
    }
}
