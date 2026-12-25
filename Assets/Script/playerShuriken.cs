using UnityEngine;

public class playerShuriken : MonoBehaviour
{
    enemyHP EN;//enemySpawnerを取得するための変数

    [Header("手裏剣の設定")]
    public float shurikenSpeed;//矢の移動速度
    public float shurikenTime;//矢が存在する時間
    public float shurikenDamage;//手裏剣の攻撃力

    public Vector2 shurikenDirection;//攻撃方向を保存する変数
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, shurikenTime);//時間がたつとこのオブジェクトが消滅する
    }

    // Update is called once per frame
    void Update()
    {
        //保存した方向に矢を飛ばす
        transform.Translate(shurikenDirection.x * shurikenSpeed * Time.deltaTime, shurikenDirection.y * shurikenSpeed * Time.deltaTime, 0.0f, Space.World);

    }
    void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("enemy") || collision.CompareTag("boss"))
        {
            EN = collision.gameObject.GetComponent<enemyHP>();//enemyHP.csを取得する

            if (EN != null)//enemyHP.csが取得できていたら
            {
                EN.Damage(shurikenDamage);
                Destroy(gameObject);//消滅させる
            }
        }
    }
}
