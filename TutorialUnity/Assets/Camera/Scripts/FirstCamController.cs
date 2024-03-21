using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstCamController : MonoBehaviour
{
    [SerializeField] private Transform viewPort;
    [SerializeField] private int limitAngle = 60;

    // 카메라 회전 제어를 위한 변수
    [SerializeField] private float mouseSensivity;

    private float verticalRot;  // 오일러 회전 수치를 저장해두기 위한 값
    private Vector2 mouseInput;

    [SerializeField] private bool inverseLook; // true 마우스 상하 반전, false이면 정상

    // 1인칭 카메라를 플레이어의 자식으로 귀속시키지 않고 플레이어를 따라오게하기 위해
    // 카메라를 변수로 가져온다.
    [SerializeField] private Camera firstCam;   // 1인칭 카메라 게임오브젝트를 사용하기 위한 변수
    // 1인칭 카메라 게임오브젝트를 사용하기 위한 변수

    private void Awake()
    {
        mouseSensivity = 1f;
    }

    // Start is called before the first frame update
    void Start()
    {
        // 마우스 커서를 제한 하는 파트
        Cursor.visible = false; // 메뉴, 옵션 버튼 클릭시 마우스 버튼이 보이게 한다.
        Cursor.lockState = CursorLockMode.Locked; // 마우스가 게임 창 밖으로 못나가게 해준다.
    }

    // Update is called once per frame
    void Update()
    {
        float inverseValue = inverseLook ? -1 : 1; // inverseValue - inverseLook Bool 값에 따라 마우스 회전을 변경할 수 있게 된다.
        float rotationX = Input.GetAxisRaw("Mouse X");
        float rotationY = Input.GetAxisRaw("Mouse Y") * inverseValue;

        mouseInput = new Vector2(rotationX, rotationY) * mouseSensivity;

        transform.rotation = Quaternion.Euler
        (
            // 좌우 회전
            transform.rotation.eulerAngles.x,
            transform.rotation.eulerAngles.y + mouseInput.x,
            transform.rotation.eulerAngles.z
        );

        // Quaternion.Euler 함수 ( 매개변수로 x,y,z에 각 축의 0~360 회전 수치를 입력하면) 그 수치만큼 회전한 쿼터니언

        // 상하 회전

        verticalRot -= mouseInput.y;
        // 첫번째 인자로 들어간 값이 최소 최대 갑승ㄹ 넘어서지 않게 해준다.
        verticalRot = Mathf.Clamp(verticalRot, -limitAngle, limitAngle);


        viewPort.rotation = Quaternion.Euler
        (
             verticalRot,
             viewPort.rotation.eulerAngles.y,
             viewPort.rotation.eulerAngles.z
        );
    }

    private void LateUpdate()
    {
        // 1인칭 카메라의 회전역할을 하는 viewport의 position과 위치를 맞춰준다.
        firstCam.transform.position = viewPort.position;
        firstCam.transform.rotation = viewPort.rotation;

        // 선형 보간법으로 회전을 부드럽게 적용해보기
    }
}
