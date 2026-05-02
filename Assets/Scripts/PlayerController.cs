using UnityEngine;

public class PlayerController : MonoBehaviour

    
{
    float hiz = 5f;
    public GameObject lazerPrefab;
    public GameObject GameOverScreen;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float horizontalMove = Input.GetAxis("Horizontal");
        float verticalMove = Input.GetAxis("Vertical");
        
        Vector2 hareketVektoru = new Vector2(horizontalMove, verticalMove);

        transform.Translate(hareketVektoru.normalized*hiz*Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space)&& Time.timeScale == 1f)
        {
            Instantiate(lazerPrefab, transform.position, Quaternion.identity);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Enemy"))
        {
            Time.timeScale = 0f;
            GameOverScreen.SetActive(true);
            
        }
    }
}
