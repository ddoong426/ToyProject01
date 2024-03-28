using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimatorManager : MonoBehaviour
{
    PlayerManager player;

    [Header("#애니메이션 제어 변수")]
    private Animator animator;

    private void Awake()
    {
        player = GetComponent<PlayerManager>();
        animator = GetComponentInChildren<Animator>();
    }

    // 애니메이션 클립의 이름을 호출하여 각 playermanager에서 애니메이션을 쉽게 호출할 수 있게 캡슐화한 함수
    public void PlayerTargetActionAnimation(string targetAnimation, bool isPerfromingAction, bool applyRootmotion = true, bool canRotate = false, bool canMove = false)
    {
        animator.CrossFade(targetAnimation, 0.2f);
        player.applyRootMotion = applyRootmotion;
        player.canRotate = canRotate;
        player.canMove = canMove;
        player.isPerformingAction = isPerfromingAction;
    }
}
