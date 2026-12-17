using UnityEngine;

public class enemySpawner : MonoBehaviour
{
    [Header("敵の生成設定")]
    public GameObject DashEnemys;  // 突進型の敵
    public GameObject BowEnemys;   // 弓型の敵
    public GameObject SwordEnemys; // 剣型の敵
    public int DashEnemyCount;//生成する敵の数
    public int BowEnemyCount;//生成する敵の数
    public int SwordEnemyCount;//生成する敵の数
    public int aliveEnemyCount = 0;//敵が生成されたときに増える

    [Header("敵の生成範囲")]
    public float minX; // X座標の最小値
    public float maxX; // X座標の最大値
    public float minY; // Y座標の最小値
    public float maxY; // Y座標の最大値

    [Header("ウェーブの管理")]
    public int wave = 1;//現在のウェーブ数
    public int maxWaves;//最大ウェーブ数
    public float waveTime;//ウェーブの休憩時間

    float waveTimer = 0.0f;//ウェーブの休憩時間を保存する変数

    //生成たした場所を保存する変数
    int upCount = 0;    // 上から生成した数
    int downCount = 0;  // 下から生成した数
    int rightCount = 0; // 右から生成した数
    int leftCount = 0;  // 左から生成した数

    bool isClear = false; // ゲームクリアしたか

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        aliveEnemyCount = 0;//カウントリセット

        //敵の種類と生成数を関数に渡す
        SpawnEnemy(DashEnemys, DashEnemyCount);
        SpawnEnemy(BowEnemys, BowEnemyCount);
        SpawnEnemy(SwordEnemys, SwordEnemyCount);
    }

    // Update is called once per frame
    void Update()
    {
        //ウェーブが進むorゲームクリア
        if (aliveEnemyCount == 0 && isClear == false)
        {
            if (maxWaves == wave)
            {
                isClear = true;
                Debug.Log("ゲームクリア");
            }
            else
            {
                //ウェーブの休憩時間
                waveTimer += Time.deltaTime;
                if (waveTimer >= waveTime)
                {
                    wave++;//ウェーブが進む

                    //敵の生成数を増やす
                    DashEnemyCount++;
                    SpawnEnemy(DashEnemys, DashEnemyCount);
                    BowEnemyCount++;
                    SpawnEnemy(BowEnemys, BowEnemyCount);
                    SwordEnemyCount++;
                    SpawnEnemy(SwordEnemys, SwordEnemyCount);

                    waveTimer = 0.0f;//タイマーリセット
                }
            }
        }
    }

    void SpawnEnemy(GameObject enemyPrefab, int count)
    {
        //敵を出す
        for (int i = 0; i < count; i++)
        {
            //ランダムな範囲
            float x = Random.Range(minX, maxX); //取得した座標の保存(最小、最大)
            float y = Random.Range(minY, maxY); //取得した座標の保存

            int side = Random.Range(0, 4);// 出現方向を決定

            int minCount = Mathf.Min(upCount, downCount, rightCount, leftCount);

            //出現方向を選びなおす処理
            while (side == 0 && upCount - minCount >= 2 ||      //atodekaku
                   side == 1 && downCount - minCount >= 2 ||    //
                   side == 2 && rightCount - minCount >= 2 ||   //
                   side == 3 && leftCount - minCount >= 2)      //
            {
                side = Random.Range(0, 4);
            }

            // 上から出現
            if (side == 0)
            {
                y = maxY;
                upCount++;
            }
            // 下から出現
            else if (side == 1)
            {
                y = minY;
                downCount++;
            }
            // 右から出現
            else if (side == 2)
            {
                x = maxX;
                rightCount++;
            }
            // 左から出現
            else if (side == 3)
            {
                x = minX;
                leftCount++;
            }

            Vector3 spawnPosition = new Vector3(x, y, 0.0f);//生成座標を作る
            //敵を現在座標に生成する(prefab、座標、回転)
            Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            aliveEnemyCount++;
        }
    }
    //ウェーブごとに敵の構成を変えれるようにする
    void WaveEnemys()
    {




    }
}
