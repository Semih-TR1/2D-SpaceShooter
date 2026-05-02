using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameObject GameStartPanel;
    public GameObject GameEndPanel;
    
    public GameObject ScoreText;
   

    public TextMeshProUGUI puanYazisi;
    private int guncelPuan = 0;

    private void Awake()
    {
        Time.timeScale = 0f;

        if(instance == null)
        {
            instance = this;
        }
    }
    void Update()
    {
        // Klavyeden Boþluk (Space) tuþuna basýldý mý?
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 1. Durum: Ana menü paneli aktif (görünür) durumdaysa
            if (GameStartPanel.activeSelf)
            {
                OyunaBasla();
            }
            // 2. Durum: Ölüm ekraný paneli aktif durumdaysa
            // Not: gameOverPaneli'ni Image olarak tanýmladýðýmýz için .gameObject yazarak objesine ulaþýyoruz
            else if (GameEndPanel.gameObject.activeSelf)
            {
                TekrarOyna();
            }
        }
    }
    public void PuanEkle(int miktar)
    {
        guncelPuan += miktar;
        puanYazisi.text = "Puan: " + guncelPuan;
    }
    public void OyunaBasla()
    {
        Time.timeScale = 1f;
        GameStartPanel.SetActive(false);
        ScoreText.SetActive(true);

    }
    public void TekrarOyna()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void CikisYap()
    {
        Debug.Log("Oyundan çýkýlýyor...");
        Application.Quit();
    }
}
