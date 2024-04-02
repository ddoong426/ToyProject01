using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class TitleManager : MonoBehaviour
{
    public void GameStart()
    {
        // 저장 Application.persistantDataPath 경로에 데이터를 List화 해서, maxCount 지정을 해줘야 합니다.


        LoadingUI.LoadScene("CameraScene");
    }

    public void GameQuit()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#endif

        Application.Quit();
    }
}
