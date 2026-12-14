using UnityEngine;

public class sword : MonoBehaviour
{
    [Header("剣攻撃の設定")]
    public float swordTime; // 攻撃範囲が存在する時間

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, swordTime);//時間がたつとこのオブジェクトが消滅する

    }

    // Update is called once per frame
    void Update()
    {

    }
    //当たり判定とダメ処理やれYO

}
