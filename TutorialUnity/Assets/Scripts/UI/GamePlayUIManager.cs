using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayUIManager : MonoBehaviour
{
    // 싱글톤 매니저

    [SerializeField] private GameObject UIGameObject;

    // True이면 UIManager를 호출하고, false이면 닫는다.
    private bool isOpen = false;

    private void Update()
    {
        // ESC 버튼을 눌렀을 때 Setting 화면을 호출하고 닫는 코드
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isOpen = !isOpen;
            CallSettingUI(isOpen);
        }
    }

    private void CallSettingUI(bool isOpen)
    {
        UIGameObject.SetActive(isOpen);
    }

    public void ReturnToTitleScene()
    {

    }

    public void GameQuit()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#endif

        Application.Quit();
    }
}
