using CameraSetting;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class PlayerManager : MonoBehaviour, ISaveManager
{
    [Header("Common Player Data")]
    [HideInInspector] public CharacterController characterController;
    [HideInInspector] public Animator animator;

    [Header("플레이어 제약 조건")]
    public bool isPerformingAction = false;
    public bool applyRootMotion = false;
    public bool canRotate = true;
    public bool canMove = true;
    public bool canCombo = false;

    [Header("Player Manager Script")]
    [HideInInspector] public PlayerAnimatorManager PlayerAnimationManager;
    [HideInInspector] public PlayerMovementManager playerMovementManager;
    private void Awake()
    {
        PlayerAnimationManager = GetComponent<PlayerAnimatorManager>();
        playerMovementManager = GetComponent<PlayerMovementManager>();
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    public void SaveData(ref GameData gameData) // GameData 클래스의 플레이어의 현재 좌표를 저장
    {
        gameData.x = transform.position.x;
        gameData.y = transform.position.y;
        gameData.z = transform.position.z;
    }

    public void LoadData(GameData gameData)
    {
        Debug.Log($"x,y,z : {gameData.x}, {gameData.y}, {gameData.z}");
        Vector3 loadPlayerPos = new Vector3(gameData.x, gameData.y, gameData.z);
        Debug.Log("loadPlayerPos : " + loadPlayerPos);
        transform.position = loadPlayerPos;
    }
}
