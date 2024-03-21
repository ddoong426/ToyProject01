using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICollisionable
{
    // Player(공)과 부딪힌 객체가 특정 방향으로 날라가는 기능을 인터페이스로 구현하겠다.

    public void CollidWithPlayer(Transform player, float pPower);
}

public class SampleEnemy : MonoBehaviour, ICollisionable
{
    // 플레이어의 방향 ( 정중앙 )
    // 밖으로 떨어지면 안되는 게임 -> 정중앙의 위치를 고수하는 것.
    // 적의 행동을 만드는 알고리즘 AI 행동 패턴

    [SerializeField] public GameObject centerPoint;
    [SerializeField] public float enemyMoveSpeed;
    private Rigidbody rigidbody;
    private Vector3 targetDirection;

    [SerializeField] private float pushPower ;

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

        if (transform.position.y < -5f)
        {
            gameObject.SetActive(false);
            // Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("DestroyZone"))
        {
            other.gameObject.SetActive(false);
            // Destroy(other.gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("적과 충돌하였음.");
            // 적과 충돌했을 때 적이 밖으로 더 잘 날라가게 해주는 기능을 추가해본다.


            // 충돌(플레이어)가 Enemy 방향을 구한다 ( normalized을 통해 힘의 크기를 뺀 방향만 구할 수 있다.)
            Vector3 powerVector = (transform.position - collision.transform.position).normalized;
            // Enemy가 갖고 있는 Rigidbody를 참조해서 Enemy의 물리 효과를 구현할 수 있다.
            // EnemyRigidbody. AddForce 함수를 이용해서 Enemy가 충돌할 때 더 크게 날라갈도록 변경하였다.
            rigidbody.AddForce(powerVector * pushPower, ForceMode.Impulse);
        }
    }

    public void CollidWithPlayer(Transform player, float pPower)
    {
        // 플레이어와 충돌했을 때 객체가 날라가는 로직을 작성해주면 됩니다.
        Debug.Log("Collide인터페이스가 호출됨!");

        // 날라갈 방향 - 출발할 위치(Player)
        Vector3 awayVector = (transform.position - player.transform.position).normalized;


        rigidbody.AddForce(awayVector * pPower, ForceMode.Impulse);
    }
}
