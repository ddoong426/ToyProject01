using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SamplePlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private GameObject gameObject;

    private Rigidbody rigidbody;

    // Start is called before the first frame update
    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float h = Input.GetAxis("Horizental");
        float v = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(h, 1, v).normalized;

        rigidbody.AddForce(direction * moveSpeed, ForceMode.Force);
        // ForceMode
        // Acceleration : 지속적인 힘을 받고 무게에 적용x
        // Force : 지속적인 힘을 받고 무게에 적용o
        // Impuse : 순간적인 힘을 받고 무게에 적용o
        // VelocityChange : 순간적인 힘을 받고 무게에 적용x
    }
}
