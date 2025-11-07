using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
public class Coin : MonoBehaviour
{
    private GameManager gameManager;
    public int scoreValue;
    //public AudioSource crashSound; (ses efektleri eklemek için)

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //score value gamemanager scriptinde oluþturacaðým bir metoda parametre olarak gönderilcek
            gameManager.AddScore(scoreValue);

            //coinSound.Play(); (coin topladýðýnda çýkýcak efekt.)
            //objeyi yok edicez. bunun için ekstra da in trigger kýsmýný aç.
            Destroy(this.gameObject);
        }
    }
}
