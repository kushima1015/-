using UnityEngine;

public class enemyHP : MonoBehaviour
{
    [Header("敵のHP設定")]
    public float maxHP; // 敵の最大HP
    public float hp;    // 敵の現在のHP

    enemySpawner spawner;//enemySpawnerを取得するための変数

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hp = maxHP;//最大HPを代入する

        //エネミースポーナーを取得する
        spawner = FindFirstObjectByType<enemySpawner>();
    }

    //HPがなくなると死ぬ
    void Update()
    {
        if (hp <= 0) 
        {
            Destroy(gameObject);//このオブジェクトが消滅する
            spawner.aliveEnemyCount--;//死んだらカウントが減る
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
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("player"))
        {
            Damage(30.0f);//仮のダメージ処理
        }
    }
}
