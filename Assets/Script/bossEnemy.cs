using UnityEngine;

public class bossEnemy : MonoBehaviour
{
    GameObject player;//player参照用変数
    enemyHP HP;//enemyHP.csを取得するための変数

    Vector2 direction;//プレイヤーに向かう方向
    Vector2 attackDirection;//攻撃開始時に保存した方向

    public enum bossAttacType//敵の攻撃パターン
    {
        Dash,   //突進攻撃
        Bow,     //弓攻撃
        Sword   //剣攻撃
    }

    [Header("敵の共通設定")]
    public bossAttacType attacType;//ボスの攻撃パターン保存する変数
    public float kyori;//プレイヤーとの距離
    float angle;//角度を保存する変数


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("player");//変数はplayerタグ
        HP = GetComponent<enemyHP>();
    }

    // Update is called once per frame
    void Update()
    {
        // プレイヤーが存在しない場合は処理を行わない
        if (player == null) return;

        //playerに向かう方向を決める
        direction = player.transform.position - transform.position;
        // 距離に関係なく移動速度を一定にする
        direction = direction.normalized;

        // プレイヤーと敵自身の距離を求める
        kyori = Vector2.Distance(player.transform.position, transform.position);

        BossAttackInterval();//ボスのHPによって攻撃頻度を変える関数

        if (attacType == bossAttacType.Dash)
        {
            DashAttack();//連続突進の関数
        }
        else if (attacType == bossAttacType.Bow)
        {
            BowAttack();//弓攻撃の関数
        }
        else if (attacType == bossAttacType.Sword)
        {
            SwordAttack();//回転切り攻撃の関数
        }
    }
    //-----------------------------------------------------------------------------------
    //攻撃パターンを決める関数
    void AttackSequence()
    {
        //突進の次は剣
        if (attacType == bossAttacType.Dash)
        {
            attacType = bossAttacType.Sword;
        }
        //剣の次は弓
        else if (attacType == bossAttacType.Sword)
        {
            attacType = bossAttacType.Bow;
        }
        //弓の次は突進
        else if (attacType == bossAttacType.Bow)
        {
            attacType = bossAttacType.Dash;
        }
    }
    //--------------------------------------------------------------------------------------------
    //ボスのHPによって攻撃頻度を変える関数

    public float AttackInterval;//攻撃間隔の倍率を保存する

    void BossAttackInterval()
    {
        float restHp = HP.hp / HP.maxHP;

        //HPが50%以上の時
        if (restHp >= 0.5f)
        {
            AttackInterval = 1.0f;
        }
        //HPが30%以上
        else if (restHp >= 0.3f)
        {
            AttackInterval = 0.9f;
        }
        //HPが30%未満
        else
        {
            AttackInterval = 0.8f;
        }


    }
    //-------------------------------------------------------------------------------------------------
    //突進攻撃のプログラム
    public enum DashState
    {
        Move,     //playerに近づく
        Charge,   //力を溜める
        Attack,   //突進攻撃
        Wait      //攻撃後の硬直
    }

    [Header("突進攻撃の設定")]
    public float dashAttacDistance;//敵の攻撃開始距離
    public DashState dashState = DashState.Move;
    public float DashSpeed;//突進攻撃の敵の移動速度  
    public float dashChargeTime; // 力を溜める時間
    public float dashAttackSpeed;//突進攻撃スピード
    public float dashAttackTime;//突進する時間
    public float dashWaitTime;//硬直時間
    public int maxDashCount;//連続突進攻撃の回数

    int dashCount = 0;//突進攻撃の回数
    float dashTimer = 0.0f;// 経過時間を保存する変数

    //突進敵の関数
    void DashAttack()
    {
        //プレイヤーに近づく状態
        if (dashState == DashState.Move)
        {
            dashTimer = 0.0f; //リセット
            dashCount = 0;    //リセット
            if (kyori > dashAttacDistance)
            {
                //自動でplayerに向かう
                transform.Translate(direction.x * DashSpeed * Time.deltaTime, direction.y * DashSpeed * Time.deltaTime, 0.0f, Space.World);
            }
            else
            {
                dashTimer = 0.0f;//タイマーリセット
                dashState = DashState.Charge;//力を溜める状態に変更する
            }
        }
        //溜めの処理
        else if (dashState == DashState.Charge)
        {
            //経過時間の加算
            dashTimer += Time.deltaTime;

            //ため終わると
            if (dashTimer >= dashChargeTime)
            {
                attackDirection = direction;//突進方向の保存

                dashTimer = 0.0f; // タイマーリセット
                dashState = DashState.Attack;//突進状態へ移行する
            }
        }
        //突進状態の処理
        else if (dashState == DashState.Attack)
        {
            //経過時間の加算
            dashTimer += Time.deltaTime;

            //突進攻撃          
            transform.Translate
                (attackDirection.x * dashAttackSpeed * Time.deltaTime,
                attackDirection.y * dashAttackSpeed * Time.deltaTime,
                0.0f, Space.World);
            //突進が終わった後の処理
            if (dashTimer >= dashAttackTime)
            {
                dashCount++;//突進回数＋１
                dashTimer = 0.0f;//タイマーリセット
                //まだ連続突進回数が残っていたら
                if (maxDashCount > dashCount)
                {
                    dashState = DashState.Charge;
                }
                //すべての突進が終わったら
                else
                {
                    dashState = DashState.Wait;//硬直状態へと移行
                }
            }



        }
        //攻撃後の硬直処理
        else if (dashState == DashState.Wait)
        {
            //経過時間の加算
            dashTimer += Time.deltaTime;
            //硬直状態の後の処理
            if (dashTimer >= dashWaitTime * AttackInterval)
            {
                dashTimer = 0.0f;//タイマーリセット
                dashState = DashState.Move;//通常状態へと移行

                AttackSequence();//次の攻撃パターンへの移行
            }

        }
    }
    //------------------------------------------------------------------------------------------
    //------------------------------------------------------------------------------------------
    //弓攻撃のプログラム
    public enum BowState
    {
        Move,     //playerとの距離を調整する
        Charge,   //弓を引く
        Attack,   //矢を発射する
        Wait      //攻撃後の硬直
    }

    [Header("弓攻撃の設定")]
    public float bowAttacDistance;//敵の攻撃開始距離
    public BowState bowState = BowState.Move;
    public float BowSpeed;//弓攻撃の敵の移動速度
    public float bowChargeTime; //弓を構える時間
    public float bowWaitTime;//硬直時間
    public int arrowCount = 8;//一度に生成する矢の数
    public GameObject Arrow; // 生成する矢のPrefab

    float bowTimer = 0.0f;         // 経過時間を保存する変数


    void BowAttack()
    {
        if (bowState == BowState.Move)
        {
            if (kyori > bowAttacDistance)
            {
                //自動でplayerに向かう
                transform.Translate(direction.x * BowSpeed * Time.deltaTime, direction.y * BowSpeed * Time.deltaTime, 0.0f, Space.World);
            }
            //動作変更
            else
            {
                bowTimer = 0;//タイマーリセット
                bowState = BowState.Charge;//弓を引く状態に変更する
            }
        }
        //弓を引く処理
        else if (bowState == BowState.Charge)
        {
            //経過時間の加算
            bowTimer += Time.deltaTime;

            //ため終わると
            if (bowTimer >= bowChargeTime)
            {
                bowTimer = 0.0f; // タイマーリセット
                bowState = BowState.Attack;//矢を飛ばす状態へ移行する
            }
        }
        //矢を発射する処理
        else if (bowState == BowState.Attack)
        {
            //矢と矢の角度の間隔
            float shotAngle = 360.0f / arrowCount;
            for (int i = 0; i < arrowCount; i++)
            {
                //矢の発射角度を求める
                angle = shotAngle * i;
                //角度から矢の移動方向を決める
                Vector2 shotDirection = Quaternion.Euler(0.0f, 0.0f, angle) * Vector3.right;

                //矢を敵の現在座標に生成する(prefab、座標、回転)
                GameObject newArrow = Instantiate(Arrow,
                transform.position,
                Quaternion.Euler(0.0f, 0.0f, angle));//オブジェクトを生成する
                //生成した矢に発射方向を渡す
                newArrow.GetComponent<arrow>().arrowDirection = shotDirection;
            }
            bowTimer = 0.0f; // タイマーリセット
            bowState = BowState.Wait;//硬直状態へ移行する
        }
        //硬直状態の処理
        else if (bowState == BowState.Wait)
        {
            //経過時間の加算
            bowTimer += Time.deltaTime;
            //硬直状態の後の処理
            if (bowTimer >= bowWaitTime * AttackInterval)
            {
                bowTimer = 0.0f;//タイマーリセット
                bowState = BowState.Move;//通常状態へと移行

                AttackSequence();//次の攻撃パターンへの移行

            }
        }

    }
    //-------------------------------------------------------------------------------------------------------
    //-----------------------------------------------------------------------------------------------------------
    //剣攻撃敵のスクリプト
    public enum SwordState
    {
        Move,     //playerに近づく
        Charge,   //力を溜める
        Attack,   //突進攻撃
        Wait      //攻撃後の硬直
    }

    [Header("剣攻撃の設定")]
    public float swordAttacDistance;//敵の攻撃開始距離
    public SwordState swordState = SwordState.Move;
    public float swordSpeed;//敵の移動速度  
    public float swordChargeTime; // 力を溜める時間
    public float swordWaitTime;//硬直時間
    public GameObject Sword; // 生成する剣攻撃のPrefab

    float swordTimer = 0.0f;         // 経過時間を保存する変数

    void SwordAttack()
    {
        //プレイヤーに近づく状態
        if (swordState == SwordState.Move)
        {
            if (kyori > swordAttacDistance)
            {
                //自動でplayerに向かう
                transform.Translate(direction.x * swordSpeed * Time.deltaTime, direction.y * swordSpeed * Time.deltaTime, 0.0f, Space.World);
            }
            else
            {
                swordTimer = 0.0f;//タイマーリセット
                swordState = SwordState.Charge;//力を溜める状態に変更する
            }
        }
        //溜めの処理
        else if (swordState == SwordState.Charge)
        {
            //経過時間の加算
            swordTimer += Time.deltaTime;

            //ため終わると
            if (swordTimer >= swordChargeTime)
            {
                swordTimer = 0.0f; // タイマーリセット
                swordState = SwordState.Attack;//剣攻撃へ移行する
            }
        }
        //剣攻撃の処理
        else if (swordState == SwordState.Attack)
        {
            //ボスの中心に円形の攻撃範囲を生成する
            Instantiate(Sword, transform.position, Quaternion.identity);

            swordTimer = 0.0f;//タイマーリセット
            swordState = SwordState.Wait;//硬直状態へと移行
        }
        //攻撃後の硬直処理
        else if (swordState == SwordState.Wait)
        {
            //経過時間の加算
            swordTimer += Time.deltaTime;
            //硬直状態の後の処理
            if (swordTimer >= swordWaitTime * AttackInterval)
            {
                swordTimer = 0.0f;//タイマーリセット
                swordState = SwordState.Move;//通常状態へと移行

                AttackSequence();//次の攻撃パターンへの移行
            }
        }


    }

}
