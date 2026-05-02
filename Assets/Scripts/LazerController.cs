using UnityEngine;

public class LazerController : MonoBehaviour
{
    float mermiHizi = 15f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       Destroy(gameObject, 3f); 
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.up*mermiHizi*Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy")) {
            GameManager.instance.PuanEkle(1);
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
