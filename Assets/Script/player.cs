using UnityEngine;
using UnityEngine.InputSystem;

public class player : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (isDash == true)
        {
            playerDash();//ダッシュする
        }
        else //isDash == falseのとき
        {
            movePlayer();//プレイヤー移動に関する関数

            frontAttack();//手裏剣攻撃

            dashCoolTimer -= Time.deltaTime;//クールタイムを減らす
            dashCoolTimer = Mathf.Clamp(dashCoolTimer, 0.0f, dashCoolTime);//下限
        }
        MoveLimit();//プレイヤーの移動範囲
    }
    //-----------------------------------------------------------------------------------------------------
    [Header("プレイヤーの移動設定")]
    public float moveSpeed;//移動速度
    Vector2 moveDirection;//速度が変わらないようにする変数
    Vector2 keepDirection = Vector2.right;//最後に移動した方向

    [Header("プレイヤーのダッシュ設定")]
    public float dashSpeed;//ダッシュ速度
    public float dashTime;//ダッシュする時間
    public float dashCoolTime;//クールタイムの長さ

    float dashTimer;//ダッシュする時間を保存する
    float dashCoolTimer;//クールタイムの残り時間
    public bool isDash = false;//現在ダッシュ中か

    Vector2 dashDirection;//ダッシュした方向

    void movePlayer()
    {
        //↓どの方向に移動するかを保存する変数
        moveDirection = Vector2.zero;//毎フレーム移動方向を０にする


        if (Keyboard.current.wKey.isPressed)
        {
            moveDirection += Vector2.up;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            moveDirection += Vector2.left;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            moveDirection += Vector2.down;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            moveDirection += Vector2.right;
        }

        moveDirection = moveDirection.normalized;//正規化して斜め移動の速度をあわせる

        if (moveDirection != Vector2.zero)//移動入力があるとき
        {
            keepDirection = moveDirection;//移動した方向を保存する
        }
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);//移動する

        if (Keyboard.current.spaceKey.wasPressedThisFrame && dashCoolTimer <= 0.0f)
        {
            isDash = true;
            dashDirection = keepDirection;//ダッシュ方向を変えられないようにする
            dashTimer = 0.0f;//リセット
        }

    }

    void playerDash()
    {
        dashTimer += Time.deltaTime;//経過時間の加算
        transform.Translate(dashDirection * dashSpeed * Time.deltaTime, Space.World);

        if (dashTimer >= dashTime)
        {
            isDash = false;
            dashCoolTimer = dashCoolTime;//クールタイムリセット
        }
    }
    //-----------------------------------------------------------------------------------------------------
    //プレイヤーの移動範囲
    [Header("プレイヤーの移動範囲の設定")]
    public float minX;//移動できるxの最小範囲
    public float maxX;//移動できるxの最大範囲
    public float minY;//移動できるyの最小範囲
    public float maxY;//移動できるyの最大範囲

    void MoveLimit()
    {
        Vector3 pos = transform.position;//プレイヤーの現在座標を保存するための変数

        pos = transform.position;//座標の取得
        //　　　↓指定した範囲に収める命令(制限する数値、最小値、最大値)
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;//座標の反映
    }
    //前方直線攻撃------------------------------------------------------------------------------------------
    [Header("手裏剣攻撃の設定")]
    public float shurikenOffset; // 敵の中心から剣を生成する距離

    public GameObject playerShuriken; // 生成する剣攻撃のPrefab

    float angle;//角度を保存する変数
    void frontAttack()
    {
        angle = Mathf.Atan2(keepDirection.y, keepDirection.x) * Mathf.Rad2Deg;

        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            //剣を敵の現在座標に生成する(prefab、座標、回転)
            GameObject PLshuriken = Instantiate(
                playerShuriken,
                transform.position + new Vector3(keepDirection.x * shurikenOffset, keepDirection.y * shurikenOffset, 0.0f),//出す位置と方向
                Quaternion.Euler(0.0f, 0.0f, angle));//求めた角度に回転する
            //生成した手裏剣に発射方向を渡す
            PLshuriken.GetComponent<playerShuriken>().shurikenDirection = keepDirection;

        }
    }
}
