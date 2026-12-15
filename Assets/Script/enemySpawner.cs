using UnityEngine;

public class enemySpawner : MonoBehaviour
{
    [Header("“G‚Ì¶¬İ’è")]
    public GameObject DashEnemys;  // “ËiŒ^‚Ì“G
    public GameObject BowEnemys;   // ‹|Œ^‚Ì“G
    public GameObject SwordEnemys; // Œ•Œ^‚Ì“G
    public int DashEnemyCount;//¶¬‚·‚é“G‚Ì”
    public int BowEnemyCount;//¶¬‚·‚é“G‚Ì”
    public int SwordEnemyCount;//¶¬‚·‚é“G‚Ì”

    [Header("“G‚Ì¶¬”ÍˆÍ")]
    public float minX; // XÀ•W‚ÌÅ¬’l
    public float maxX; // XÀ•W‚ÌÅ‘å’l
    public float minY; // YÀ•W‚ÌÅ¬’l
    public float maxY; // YÀ•W‚ÌÅ‘å’l

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //“G‚Ìí—Ş‚Æ¶¬”‚ğŠÖ”‚É“n‚·
        SpawnEnemy(DashEnemys, DashEnemyCount);
        SpawnEnemy(BowEnemys, BowEnemyCount);
        SpawnEnemy(SwordEnemys, SwordEnemyCount);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void SpawnEnemy(GameObject enemyPrefab, int count)
    {
        //“G‚ğo‚·
        for (int i = 0; i < count; i++)
        {
            //ƒ‰ƒ“ƒ_ƒ€‚È”ÍˆÍ
            float x = Random.Range(minX, maxX); //æ“¾‚µ‚½À•W‚Ì•Û‘¶
            float y = Random.Range(minY, maxY); //æ“¾‚µ‚½À•W‚Ì•Û‘¶

            int side = Random.Range(0, 4);// oŒ»•ûŒü‚ğŒˆ’è

            // ã‚©‚çoŒ»
            if (side == 0)
            {
                y = maxY;
            }
            // ‰º‚©‚çoŒ»
            else if (side == 1)
            {
                y = minY;
            }
            // ‰E‚©‚çoŒ»
            else if (side == 2)
            {
                x = maxX;
            }
            // ¶‚©‚çoŒ»
            else if (side == 3)
            {
                x = minX;
            }


            Vector3 spawnPosition = new Vector3(x, y, 0.0f);//¶¬À•W‚ğì‚é
            //“G‚ğŒ»İÀ•W‚É¶¬‚·‚é(prefabAÀ•WA‰ñ“])
            Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        }
    }
}
