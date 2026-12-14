using UnityEngine;

public class enemySpawner : MonoBehaviour
{
    [Header("“G‚Ì¶¬İ’è")]
    public GameObject DushuEnemys;  // “ËiŒ^‚Ì“G
    public GameObject BowEnemys;   // ‹|Œ^‚Ì“G
    public GameObject SwordEnemys; // Œ•Œ^‚Ì“G

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //“G‚ğŒ»İÀ•W‚É¶¬‚·‚é(prefabAÀ•WA‰ñ“])
        Instantiate(DushuEnemys, transform.position, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
