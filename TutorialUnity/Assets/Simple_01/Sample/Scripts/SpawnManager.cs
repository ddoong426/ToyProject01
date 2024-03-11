using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject Enemy;
    [SerializeField] private GameObject powerupObject;
    [SerializeField] private Transform enemySpawnPosition;

    // Start is called before the first frame update
    void Start()
    {
        // 한개의 적만, 특정 위치에서 생성되는 코드 작성
        SpawnEnemy();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void SpawnEnemy()
    {
        GameObject enemyObj = Instantiate(Enemy, enemySpawnPosition.position, Quaternion.identity);
        GameObject centerPoint = enemyObj.GetComponent<SampleEnemy>().CenterPoint;
    }
}
