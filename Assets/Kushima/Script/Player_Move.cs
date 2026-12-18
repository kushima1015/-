using UnityEngine;

public class Player_Move : MonoBehaviour
{
    //移動速度
    public float speed = 3.0f;

    // Update is called once per frame
    void Update()
    {
        // Wキー：前進（上へ）
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(0, speed * Time.deltaTime, 0);
        }
        // Sキー：後退（下へ）
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(0, -speed * Time.deltaTime, 0);
        }
        // Aキー：左へ
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(-speed * Time.deltaTime, 0, 0);
        }
        // Dキー：右へ
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(speed * Time.deltaTime, 0, 0);
        }
    }
}