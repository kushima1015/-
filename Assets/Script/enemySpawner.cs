using UnityEngine;

public class enemySpawner : MonoBehaviour
{
    [Header("敵の生成設定")]
    public GameObject DushuEnemys;  // 突進型の敵
    public GameObject BowEnemys;   // 弓型の敵
    public GameObject SwordEnemys; // 剣型の敵
    public int DushEnemyCount;//生成する敵の数
    public int BowEnemyCount;//生成する敵の数
    public int SwordEnemyCount;//生成する敵の数

    [Header("敵の生成範囲")]
    public float minX; // X座標の最小値
    public float maxX; // X座標の最大値
    public float minY; // Y座標の最小値
    public float maxY; // Y座標の最大値

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //突進敵を出す
        for (int i = 0; i < DushEnemyCount; i++) 
        {
            //ランダムな範囲
            float x=Random.Range(minX, maxX); //取得した座標の保存
            float y=Random.Range(minY, maxY); //取得した座標の保存
                                              
            int side = Random.Range(0, 4);// 出現方向を決定

            // 上から出現
            if (side == 0)
            {
                y = maxY;
            }
            // 下から出現
            else if (side == 1)
            {
                y = minY;
            }
            // 右から出現
            else if (side == 2)
            {
                x = maxX;
            }
            // 左から出現
            else if (side == 3)
            {
                x = minX;
            }


            Vector3 spawnPosition = new Vector3(x, y, 0.0f);//生成座標を作る
            //敵を現在座標に生成する(prefab、座標、回転)
            Instantiate(DushuEnemys, spawnPosition, Quaternion.identity);
        }
        //弓敵を倒す
        for (int i = 0; i < BowEnemyCount; i++)
        {
            //ランダムな範囲
            float x = Random.Range(minX, maxX); //取得した座標の保存
            float y = Random.Range(minY, maxY); //取得した座標の保存

            int side = Random.Range(0, 4);// 出現方向を決定

            // 上から出現
            if (side == 0)
            {
                y = maxY;
            }
            // 下から出現
            else if (side == 1)
            {
                y = minY;
            }
            // 右から出現
            else if (side == 2)
            {
                x = maxX;
            }
            // 左から出現
            else if (side == 3)
            {
                x = minX;
            }


            Vector3 spawnPosition = new Vector3(x, y, 0.0f);//生成座標を作る
            //敵を現在座標に生成する(prefab、座標、回転)
            Instantiate(BowEnemys, spawnPosition, Quaternion.identity);
        }
        //剣敵を出す
        for (int i = 0; i < SwordEnemyCount; i++)
        {
            //ランダムな範囲
            float x = Random.Range(minX, maxX); //取得した座標の保存
            float y = Random.Range(minY, maxY); //取得した座標の保存

            int side = Random.Range(0, 4);// 出現方向を決定

            // 上から出現
            if (side == 0)
            {
                y = maxY;
            }
            // 下から出現
            else if (side == 1)
            {
                y = minY;
            }
            // 右から出現
            else if (side == 2)
            {
                x = maxX;
            }
            // 左から出現
            else if (side == 3)
            {
                x = minX;
            }


            Vector3 spawnPosition = new Vector3(x, y, 0.0f);//生成座標を作る
            //敵を現在座標に生成する(prefab、座標、回転)
            Instantiate(SwordEnemys, spawnPosition, Quaternion.identity);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
