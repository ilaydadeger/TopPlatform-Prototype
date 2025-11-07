using UnityEngine;

public class LevelEndTrigger : MonoBehaviour
{

    // GameManager'ý Inspector'dan atayabilmen için public bir deðiþken tanýmlýyoruz.
    public GameManager gameManager;

    // Baþka bir obje, bu objenin tetikleme alanýna (trigger) girdiðinde çalýþýr.
    private void OnTriggerEnter(Collider other)
    {
        // Eðer giren obje oyuncuysa, seviye atlama fonksiyonunu çaðýr.
        // Bunu, oyuncunun "Player" tag'i olduðunu varsayarak yapýyoruz.
        if (other.CompareTag("Player"))
        {
            gameManager.LevelUp();
        }
    }
}
