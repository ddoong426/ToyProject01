using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingUI : MonoBehaviour
{
    static string nextScene; // 다음 씬으로 넘어 갈 Scene 이름의 값을 저장하는 변수

    [SerializeField] private Image progressBar;

    private void Start()
    {
        // 로딩 Process 진행해서 해당 프로세스 완료되면 다음 씬으로 이동한다.

        StartCoroutine(LoadSceneProcess());
    }

    public static void LoadScene(string SceneName)
    {
        nextScene = SceneName;

        SceneManager.LoadScene("LoadingScene");
    }

    IEnumerator LoadSceneProcess()
    {
        yield return new WaitForSeconds(0.3f);

        // SceneManager.LoadScene(); // 동기
        // SceneManager.LoadSceneAsync(nextScene); // 비동기

        AsyncOperation operation = SceneManager.LoadSceneAsync(nextScene);
        operation.allowSceneActivation = false; // 씬이 끝날 때 자동으로 다음 씬으로 이동할 것인가 ? true
        // false : 이동을 안함

        float timer = 0f;

        while(!operation.isDone)
        {
            yield return null;

            if(operation.progress < 0.9f)
            {
                progressBar.fillAmount = operation.progress;
            }
            else
            {
                timer += Time.unscaledDeltaTime;    // Time.Scale 변경
                progressBar.fillAmount += Mathf.Lerp(0.9f, 1f, timer); // 90% -> 100% 사이의 이미지 증가를 선형보간으로 표시 ( 천천히 90 -> 100 표현 )
                if (progressBar.fillAmount >= 1f)
                {
                    yield return new WaitForSeconds(1f);
                    operation.allowSceneActivation = true;
                }

                yield return null;
            }
        }
    }
}
