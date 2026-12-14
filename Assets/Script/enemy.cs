using UnityEngine;

public class enemy : MonoBehaviour
{
    GameObject player;//player参照用変数

    Vector2 direction;//プレイヤーに向かう方向
    Vector2 attackDirection;//攻撃開始時に保存した方向
    public enum AttacType//敵の攻撃パターン
    {
        Dush,   //突進攻撃
        Bow,     //弓攻撃
        Sword   //剣攻撃
    }

    [Header("敵の共通設定")]
    public AttacType attacType;//攻撃パターン保存する変数
    public float kyori;//プレイヤーとの距離
    float angle;//角度を保存する変数

    void Start()
    {
        player = GameObject.FindWithTag("player");//変数はplayerタグ
    }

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

        if (attacType== AttacType.Dush)
        {
            DushAttack();//突進敵の関数
        }
        else if (attacType == AttacType.Bow)
        {
            BowAttack();//弓敵の関数
        }
        else if (attacType == AttacType.Sword)
        {
            SwordAttack();//剣敵の関数
        }

        //Debug.Log("x:" + transform.position.x.ToString());
        //Debug.Log("y:" + transform.position.y.ToString());
    }
    //-----------------------------------------------------------------------------------
    //突進攻撃のプログラム
    public enum DushState
    {
        Move,     //playerに近づく
        Charge,   //力を溜める
        Attack,   //突進攻撃
        Wait      //攻撃後の硬直
    }
    
    [Header("突進攻撃の設定")]
    public float dushAttacDistance ;//敵の攻撃開始距離
    public DushState dushState = DushState.Move;
    public float DashSpeed ;//突進攻撃の敵の移動速度  
    public float dushChargeTime ; // 力を溜める時間
    public float dushAttackSpeed ;//突進攻撃スピード
    public float dushAttackTime ;//突進する時間
    public float dushWaitTime ;//硬直時間
   
    float dushTimer = 0.0f;         // 経過時間を保存する変数
   
    //突進敵の関数
    void DushAttack()
    {
        //プレイヤーに近づく状態
        if (dushState == DushState.Move)
        {
            if (kyori > dushAttacDistance)
            {
                //自動でplayerに向かう
                transform.Translate(direction.x * DashSpeed * Time.deltaTime, direction.y * DashSpeed * Time.deltaTime, 0.0f, Space.World);
            }
            else
            {
                dushTimer = 0.0f;//タイマーリセット
                dushState = DushState.Charge;//力を溜める状態に変更する
            }
        }
        //溜めの処理
        else if (dushState == DushState.Charge)
        { 
            //経過時間の加算
            dushTimer += Time.deltaTime;

            //ため終わると
            if (dushTimer >= dushChargeTime)
            {
                attackDirection = direction;//突進方向の保存

                dushTimer = 0.0f; // タイマーリセット
                dushState = DushState.Attack;//突進状態へ移行する
            }
        }
        //突進状態の処理
        else if (dushState == DushState.Attack)
        {
            //経過時間の加算
            dushTimer += Time.deltaTime;

            //移動速度           ↓突進方向
            transform.Translate(attackDirection.x * dushAttackSpeed * Time.deltaTime, attackDirection.y * dushAttackSpeed * Time.deltaTime, 0.0f, Space.World);
            //突進が終わった後の処理
            if (dushTimer >= dushAttackTime)
            {
                dushTimer = 0.0f;//タイマーリセット
                dushState = DushState.Wait;//硬直状態へと移行
            }


        }
        //攻撃後の硬直処理
        else if (dushState == DushState.Wait)
        {
            //経過時間の加算
            dushTimer += Time.deltaTime;
            //硬直状態の後の処理
            if (dushTimer >= dushWaitTime)
            {
                dushTimer = 0.0f;//タイマーリセット
                dushState = DushState.Move;//通常状態へと移行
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
    public float bowAttacDistance ;//敵の攻撃開始距離
    public BowState bowState = BowState.Move;
    public float BowSpeed ;//弓攻撃の敵の移動速度
    public float bowChargeTime ; //弓を構える時間
    public float bowWaitTime ;//硬直時間
    public float bowEscapeDistance;//プレイヤーから逃げ始める距離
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
            //プレイヤーから逃げる処理
            else if (kyori < bowEscapeDistance)
            {
                //プレイヤーから一定距離逃げる
                transform.Translate(-direction.x * BowSpeed * Time.deltaTime, -direction.y * BowSpeed * Time.deltaTime, 0.0f, Space.World);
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
                attackDirection = direction;//矢を撃つ方向の保存

                bowTimer = 0.0f; // タイマーリセット
                bowState = BowState.Attack;//矢を飛ばす状態へ移行する
            }
        }
        //矢を発射する処理
        else if (bowState == BowState.Attack)
        {
            //攻撃方向から角度を求める
            angle = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg;

            //矢を敵の現在座標に生成する(prefab、座標、回転)
            GameObject newArrow = Instantiate(Arrow, 
                transform.position,
                Quaternion.Euler(0.0f, 0.0f, angle));//オブジェクトを生成する
            //生成した矢に発射方向を渡す
            newArrow.GetComponent<arrow>().arrowDirection = attackDirection;
            
            bowTimer = 0.0f; // タイマーリセット
            bowState = BowState.Wait;//硬直状態へ移行する

        }
        //硬直状態の処理
        else if(bowState == BowState.Wait)
        {
            //経過時間の加算
            bowTimer += Time.deltaTime;
            //硬直状態の後の処理
            if (bowTimer >= bowWaitTime)
            {
                bowTimer = 0.0f;//タイマーリセット
                bowState = BowState.Move;//通常状態へと移行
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
    public float swordOffset; // 敵の中心から剣を生成する距離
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
                attackDirection = direction;//攻撃方向の保存

                swordTimer = 0.0f; // タイマーリセット
                swordState = SwordState.Attack;//剣攻撃へ移行する
            }
        }
        //剣攻撃の処理
        else if (swordState == SwordState.Attack)
        {
            //攻撃方向から角度を求める
            angle = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg;

            //剣を敵の現在座標に生成する(prefab、座標、回転)
            GameObject newSword = Instantiate(
                Sword, 
                transform.position + new Vector3(attackDirection.x * swordOffset, attackDirection.y * swordOffset, 0.0f),//出す位置と方向
                Quaternion.Euler(0.0f, 0.0f, angle));//求めた角度に回転する
           
            swordTimer = 0.0f;//タイマーリセット
            swordState = SwordState.Wait;//硬直状態へと移行
           
        }
        //攻撃後の硬直処理
        else if (swordState == SwordState.Wait)
        {
            //経過時間の加算
            swordTimer += Time.deltaTime;
            //硬直状態の後の処理
            if (swordTimer >= swordWaitTime)
            {
                swordTimer = 0.0f;//タイマーリセット
                swordState = SwordState.Move;//通常状態へと移行
            }
        }


    }



}
