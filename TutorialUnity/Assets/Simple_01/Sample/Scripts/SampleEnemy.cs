using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SampleEnemy : MonoBehaviour
{
    // 플레이어의 방향 ( 정중앙 )
    // 밖으로 떨어지면 안되는 게임 -> 정중앙의 위치를 고수하는 것.
    // 적의 행동을 만드는 알고리즘 AI 행동 패턴

    [SerializeField] public GameObject centerPoint;
    [SerializeField] public float enemyMoveSpeed;
    private Rigidbody rigidbody;
    private Vector3 targetDirection;

    public GameObject CenterPoint
    {
        get => centerPoint;
        set => centerPoint = value;
    }

    // 벡터 : 힘의 크기와 방향을 갖고 있는 단위
    // 시작 위치가 중요하지 않다.

    // Start is called before the first frame update
    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        targetDirection = (centerPoint.transform.position - transform.position).normalized;
        rigidbody.AddForce(targetDirection * enemyMoveSpeed);
    }
}
