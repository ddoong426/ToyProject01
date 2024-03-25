using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimatorManager : MonoBehaviour
{
    [Header("#애니메이션 제어 변수")]
    private Animator animator;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    void SetAttack()
    {
        animator.SetTrigger("doAttack");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
