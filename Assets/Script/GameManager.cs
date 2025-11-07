using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour

{
    [SerializeField]
    private PlayerController playerController;
    [SerializeField]
    private float respawnDelay = 2f;
    private bool isGameEnding = false;
    private int score;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI winText;
    public GameObject WinnerUI;
    public Animator nextLevelPanelAnimator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created 
    void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
    }
    // Update is called once per frame 

    public void RespawnPlayer()
    {
        // playerController.transform.position = playerController.respawnPoint;
        if(isGameEnding == false)
        {
            isGameEnding = true;
            StartCoroutine("RespawnCoroutine");
        }
    }
    public IEnumerator RespawnCoroutine()
    {
        playerController.gameObject.SetActive(false);
        yield return new WaitForSeconds(respawnDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);//obje nesneye çarpýp corrutine çalýþtýðýnda ayný sahneyi tekrar 0dan yüklicek.Puan varsa mesela onlar da sýfýrlanacak.
        //playerController.transform.position = playerController.respawnPoint;
        //playerController.gameObject.SetActive(true);
        isGameEnding = false;
    }
    public void AddScore(int numberOfScore)
    {
        score += numberOfScore;
        scoreText.text = score.ToString();
    }

    //Level ekleme
   // public void PlayLevelCompleteAnimation()
    //{
       // WinnerUI.SetActive(true);
      //  WinnerUI.GetComponent<Animator>().Play("NewAnimation");
        // Ýsteðe baðlý olarak, animasyonu buradan tetikleyebilirsiniz.
   // }
    public void LevelUp()
    {
        // Panel'i görünür yapar.
        // WinnerUI.SetActive(true);

        // Animasyonu oynatmak için bir animator parametresi tetikler.
        // Bu parametrenin "LevelComplete" gibi bir Trigger olmasý bekleniyor.
        // GetComponent<Animator>().SetTrigger("EndTrigger");

        // 2 saniye sonra LoadNextLevel fonksiyonunu çaðýrýr.
        //PlayLevelCompleteAnimation();
        WinnerUI.SetActive(true);
        winText.text = "Seviye Tamamlandý Toplam Puan:" + score;
        Invoke("LoadNextLevel", respawnDelay);
        
    }

    // Bu fonksiyonu da eklemelisin
    public void LoadNextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}

