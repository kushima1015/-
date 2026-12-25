using Unity.VisualScripting;
using UnityEngine;

public class playerHP : MonoBehaviour
{
    [Header("プレイヤーのHP設定")]
    public int maxLife; // 敵の最大ライフ
    public int life;    // 敵の現在のライフ
    public float invincibleTime;//被ダメ後の無敵時間

    float invincibleTimer;//残りの無敵時間
    player PL;//player.csを参照するための変数
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        life = maxLife;//最初のライフを最大にする
        PL = GetComponent<player>();
    }

    // Update is called once per frame
    void Update()
    {
        if (life <= 0)
        {
            Destroy(gameObject);//ライフがなくなったら消える
            Debug.Log("ゲームオーバー");
        }
        invincibleTimer -= Time.deltaTime;//無敵時間を減らす
        invincibleTimer = Mathf.Clamp(invincibleTimer, 0.0f, invincibleTime);//下限

    }
    public void Damage(int damage)
    {
        Debug.Log("ダッシュ状態：" + PL.isDash);

        if (PL.isDash == false && invincibleTimer <= 0.0f) //ダッシュ中出ないときかつ無敵時間がないとき
        {
            life -= damage;//ダメージを受けるとライフが減る
            invincibleTimer = invincibleTime;//被ダメ時無敵時間セット
        }

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckDamage(collision.gameObject);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        CheckDamage(collision.gameObject);
    }
    void CheckDamage(GameObject enemys)
    {
        if (enemys.tag == "enemy")
        {
            Damage(1);
        }
        else if (enemys.tag == "boss")
        {
            Damage(1);
        }
        else if (enemys.tag == "bossSword")
        {
            Damage(2);
        }
    }


}
