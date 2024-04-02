using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class ResourcesLoadTest : MonoBehaviour
{
    public Image testImage;
    private int currentNumber;
    void Start()
    {
        testImage.sprite = Resources.Load<Sprite>("Album/Album_02") as Sprite; // Resources.Load 호출하는 데이터 -> Asset 저장이 된다. <T>형변환
    }

    private void Update()
    {
        // 키보드에 입력하는 1번이. 우리가 호출하는 앨범 이미지의 1번과 매칭시켜서 사용했다.

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ChangeCurrentNumber();
            ChangeTestImageDynamic(GetCurrentImageNumber());
        }

    }

    private void ChangeCurrentNumber()
    {
        // 클래스 - 정보를 담는

        currentNumber = Random.Range(1, 3);
    }

    private int GetCurrentImageNumber()
    {
        currentNumber = 0;

        return currentNumber;
    }

    public void ChangeTestImageDynamic(int value)
    {
        string path = "Album/Album_";

        path += value.ToString("D2");

        testImage.sprite = Resources.Load<Sprite>(path) as Sprite;
    }
}

