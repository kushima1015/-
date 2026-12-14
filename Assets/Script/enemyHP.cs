using UnityEngine;

public class enemyHP : MonoBehaviour
{
    [Header("敵のHP設定")]
    public float maxHP; // 敵の最大HP
    public float hp;    // 敵の現在のHP
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hp = maxHP;//最大HPを代入する
    }

    //HPがなくなると死ぬ
    void Update()
    {
        if (hp <= 0) 
        {
            Destroy(gameObject);//このオブジェクトが消滅する

        }
    }
    //ダメージをくらう処理
    public void Damage(float damage)
    {
        hp -= damage;
    }
    //プレイヤーに触れると
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "player")
        {
            Damage(30.0f);// ダメージを受ける処理
        }
    }
}
