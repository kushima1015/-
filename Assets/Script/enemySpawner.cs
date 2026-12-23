using UnityEngine;

public class enemySpawner : MonoBehaviour
{
    GameObject player;//player参照用変数

    [System.Serializable]
    public class WaveSetting//ウェーブごとに出てくる敵の設定
    {
        public int dashCount;
        public int bowCount;
        public int swordCount;
        public int bossCount;
    }
    [Header("ウェーブごとの設定")]
    public WaveSetting[] waveSettings;

    [Header("ウェーブの管理")]
    public int wave = 1;//現在のウェーブ数
    public int maxWaves;//最大ウェーブ数
    public float waveTime;//ウェーブの休憩時間

    [Header("敵の生成設定")]
    public GameObject DashEnemys;  // 突進型の敵
    public GameObject BowEnemys;   // 弓型の敵
    public GameObject SwordEnemys; // 剣型の敵
    public GameObject Boss; // ボス
    public int DashEnemyCount;//生成する敵の数
    public int BowEnemyCount;//生成する敵の数
    public int SwordEnemyCount;//生成する敵の数
    public int BossEnemyCount;
    public int aliveEnemyCount = 0;//敵が生成されたときに増える

    [Header("敵の生成範囲")]
    public float minX; // X座標の最小値
    public float maxX; // X座標の最大値
    public float minY; // Y座標の最小値
    public float maxY; // Y座標の最大値
    public float minSpawnDistance; // プレイヤーと敵の生成位置の最低距離

    [Header("ボスの生成範囲")]
    public float bossMinX;
    public float bossMaxX;
    public float bossMinY;
    public float bossMaxY;

    float waveTimer = 0.0f;//ウェーブの休憩時間を保存する変数

    //生成たした場所を保存する変数
    int upCount = 0;    // 上から生成した数
    int downCount = 0;  // 下から生成した数
    int rightCount = 0; // 右から生成した数
    int leftCount = 0;  // 左から生成した数

    bool isClear = false; // ゲームクリアしたか

    int retryCount = 0;// 座標を選び直した回数
    int maxRetryCount = 20;// 最大試行回数

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("player");//playerを取得する
        aliveEnemyCount = 0;//カウントリセット
        maxWaves = waveSettings.Length;//配列の要素数を最大ウェーブ数にする
        WaveEnemys();
        //敵の種類と生成数を関数に渡す
        SpawnEnemy(DashEnemys, DashEnemyCount);
        SpawnEnemy(BowEnemys, BowEnemyCount);
        SpawnEnemy(SwordEnemys, SwordEnemyCount);
        SpawnBoss(BossEnemyCount);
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
                    WaveEnemys();//ウェーブごとぼ敵の数を設定する
                    //敵の生成数を増やす
                    SpawnEnemy(DashEnemys, DashEnemyCount);
                    SpawnEnemy(BowEnemys, BowEnemyCount);
                    SpawnEnemy(SwordEnemys, SwordEnemyCount);
                    SpawnBoss(BossEnemyCount);

                    waveTimer = 0.0f;//タイマーリセット
                }
            }
        }
    }
    //敵を生成する
    void SpawnEnemy(GameObject enemyPrefab, int count)
    {
        //敵を出す
        for (int i = 0; i < count; i++)
        {
            retryCount = 0;// 選び直した回数のリセット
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
            //敵をだすポジションを渡す
            Vector3 spawnPosition = GetSpawnPosition(side);

            //プレイヤーと生成予定地点の距離を取得する
            float kyori = Vector2.Distance(player.transform.position, spawnPosition);
            //プレイヤーが近くにいたら湧く場所を変える
            while (kyori < minSpawnDistance && retryCount < maxRetryCount)
            {
                // 生成座標を選び直す
                spawnPosition = GetSpawnPosition(side);

                kyori = Vector2.Distance(player.transform.position, spawnPosition);
                retryCount++;//カウントを増やす

            }
            if (kyori < minSpawnDistance)
            {
                continue;//生成を見送る
            }
            //敵を現在座標に生成する(prefab、座標、回転)
            Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            aliveEnemyCount++;
            // 上から出現
            if (side == 0)
            {
                upCount++;
            }
            // 下から出現
            else if (side == 1)
            {
                downCount++;
            }
            // 右から出現
            else if (side == 2)
            {
                rightCount++;
            }
            // 左から出現
            else if (side == 3)
            {
                leftCount++;
            }

        }

    }
    //ウェーブごとに敵の構成を変えれるようにする
    void WaveEnemys()
    {
        DashEnemyCount = waveSettings[wave - 1].dashCount;
        BowEnemyCount = waveSettings[wave - 1].bowCount;
        SwordEnemyCount = waveSettings[wave - 1].swordCount;
        BossEnemyCount = waveSettings[wave - 1].bossCount;

    }
    //敵の出現位置を渡す関数
    Vector3 GetSpawnPosition(int side)
    {
        //ランダムな範囲
        float x = Random.Range(minX, maxX); //取得した座標の保存(最小、最大)
        float y = Random.Range(minY, maxY); //取得した座標の保存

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
        //返す
        return new Vector3(x, y, 0.0f);
    }
    //------------------------------------------------------------------------------------------------
    //ボスをプレイヤーの反対方向に出す
    void SpawnBoss(int count)
    {
        float centerX = (bossMinX + bossMaxX) / 2; //取得した座標の保存(最小、最大)
        float centerY = (bossMinY + bossMaxY) / 2; //取得した座標の保存

        float X;
        float Y;
        for (int i = 0; i < count; i++)
        {
            if (player.transform.position.x < centerX)
            {
                X = bossMaxX;
            }
            else
            {
                X = bossMinX;
            }
            if (player.transform.position.y < centerY)
            {
                Y = bossMaxY;
            }
            else
            {
                Y = bossMinY;
            }
            //敵をだすポジションを渡す
            Vector3 spawnPosition = new Vector3(X, Y, 0.0f);

            //敵を現在座標に生成する(prefab、座標、回転)
            Instantiate(Boss, spawnPosition, Quaternion.identity);
            aliveEnemyCount++;

        }

    }
}
