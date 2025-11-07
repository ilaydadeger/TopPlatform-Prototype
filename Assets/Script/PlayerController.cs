using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created 
    private Rigidbody rb;

    [SerializeField]
    public float pushForce = 1000f;
    private float movement;
    [SerializeField]
    private float speed = 3f;
    public Vector3 respawnPoint;
    private GameManager gameManager;
    //public AudioSource crashSound; (ses efektleri eklemek için)

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        respawnPoint = this.transform.position;
        gameManager = FindObjectOfType<GameManager>();

    }

    // Update is called once per frame 
    private void Update()

    {
        movement = Input.GetAxis("Horizontal"); //project settings �nput manager k�sm�ndaki horizontal ayarlar�n� baz al�r. 

        // Debug.Log(movement); �eklinde �al��t�r�l�r.     
    }

    private void FixedUpdate()

    {
        rb.AddForce(0, 0, pushForce * Time.fixedDeltaTime);
        //sa�a sola gitmesi i�in 
        rb.linearVelocity = new Vector3(movement * speed, rb.linearVelocity.y, rb.linearVelocity.z);

        FallDelector();
    }
    private void OnCollisionEnter(Collision other) //karakterim başlangıç pozisyonuna geri dönicek. 
    {

        if (other.collider.CompareTag("Barier"))//if içinde other ==tag("Barier")diye de kullanabilir. 
        {
            //  this.transform.position = respawnPoint; 
            gameManager.RespawnPlayer();

            // crashSound.Play(); (çarpışma sırasında ses efekti için)
        }
    }

    //Aşağı düşerken ne kadar düşeceğini
    private void FallDelector()
    {
        if (rb.position.y < -2f)
        {
            gameManager.RespawnPlayer();
        }
    }


}