using UnityEngine;

public class vendingmachine : MonoBehaviour
{
    public GameManager gameManager;

    private void OnTriggerEnter2D(Collider2D collision)
    {
      
        if (collision.CompareTag("Player"))
        {
            gameManager.TriggerNextLevel();
        }
    }
}