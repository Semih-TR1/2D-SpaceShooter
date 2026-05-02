using UnityEngine;
using System.Collections;
public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(DusmanUretmeDongusu());
    }
    IEnumerator DusmanUretmeDongusu()
    {
        while (true)
        {
            float rastgeleX = Random.Range(-8f, 8f);
            Vector2 dogumNoktasi = new Vector2(rastgeleX, 6f);
            Instantiate(enemyPrefab,dogumNoktasi,Quaternion.identity);
            yield return new WaitForSeconds(2f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
