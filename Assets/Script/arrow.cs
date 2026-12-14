using UnityEngine;

public class arrow : MonoBehaviour
{
    [Header("矢の設定")]
    public float arrowSpeed;//矢の移動速度
    public float arrowTime;//矢が存在する時間
    public Vector2 arrowDirection;//攻撃方向を保存する変数

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, arrowTime);//時間がたつとこのオブジェクトが消滅する
    }

    // Update is called once per frame
    void Update()
    {
        //保存した方向に矢を飛ばす
        transform.Translate(arrowDirection.x * arrowSpeed * Time.deltaTime, arrowDirection.y * arrowSpeed * Time.deltaTime, 0.0f, Space.World);

    }
    //当たり判定とダメ処理やれYO

}
