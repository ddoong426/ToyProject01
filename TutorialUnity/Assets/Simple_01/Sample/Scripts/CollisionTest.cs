using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionTest : MonoBehaviour
{
    Rigidbody rigid;

    private void Start()
    {
        rigid = GetComponent<Rigidbody>();
    }

    public void CollidWithPlayer(Transform player, float pPower)
    {
        // 플레이어와 충돌했을 때 객체가 날라가는 로직을 작성해주면 됩니다.
        Debug.Log("Collide인터페이스가 호출됨!");

        // 날라갈 방향 - 출발할 위치(Player)
        Vector3 awayVector = (transform.position - player.transform.position).normalized;


        rigid.AddForce(awayVector * pPower, ForceMode.Impulse);
    }
}
