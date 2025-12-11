using System;
using UnityEngine;
using UnityEngine.Animations;

public class PlayerControll : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float JumpPower = 5f;
    private bool isJump = false;
    private float gravity = -9.81f;
    private float groundGravity = -2f;

    [Header("視点設定")]
    public float mouseSensitivityX = 3f;
    public float mouseSensitivityY = 2f;
    private float verticalLookLimit = 50f;

    public Transform cam;

    [Header("視点スムーズ")]
    [SerializeField] private float SmoothX = 0.1f;
    [SerializeField] private float SmoothY = 0.0f;

    [SerializeField] private float stepInterval = 0.5f;
    private float stepTImer;

    private float targetXRot;
    private float smoothXRot;
    private float yRot;
    private float smoothYRot;

    private CharacterController characterController;
    private Vector3 velocity;

    private Animator animator;

    // ---- プレイヤー停止判定用 ----
    public bool IsStopped { get; private set; }
    public Vector3 LastMoveVelocity { get; private set; }

    private Vector3 lastPlayerPos;
    private Vector3 lastMousePos;
    private float checkTImer;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();

        // カーソルを非表示
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // マウスとプレイヤーの位置初期化
        lastMousePos = Input.mousePosition;
        lastPlayerPos = transform.position;

        // アニメーター取得
        animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        Look();
        Move();
    }

    // プレイヤー視点
    private void Look()
    {
        Vector3 mouseDelta = Input.mousePosition - lastMousePos;
        lastMousePos = Input.mousePosition;

        float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivityX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivityY;

        // 上下回転
        targetXRot -= mouseY;
        targetXRot = Mathf.Clamp(targetXRot, -verticalLookLimit, verticalLookLimit);
        yRot += mouseX;

        // スムージング
        smoothXRot = Mathf.Lerp(smoothXRot,targetXRot,SmoothX);
        smoothYRot = yRot;

        // 反映
        cam.localRotation = Quaternion.Euler(smoothXRot, 0f, 0f);
        transform.rotation = Quaternion.Euler(0, smoothYRot, 0f);
    }

    // 移動
    private void Move()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        bool isMoving = Mathf.Abs(h) > 0.01f || Mathf.Abs(v) > 0.01f;

        // シフト押し→走る
        bool isRunning = Input.GetKey(KeyCode.LeftShift) && isMoving;

        float currentMoveSpeed = isRunning ? runSpeed : walkSpeed;

        // 移動ベクトル
        Vector3 move = transform.right * h + transform.forward * v;
        move *= currentMoveSpeed;

        // ジャンプ処理
        if (characterController.isGrounded)
        {
            // 地面についたらジャンプ解除
            velocity.y = -1f; 

            // Spaceキーでジャンプ
            if (Input.GetKeyDown(KeyCode.Space))
            {
                velocity.y = JumpPower;
                isJump = true;
            }
            else
            {
                isJump = false;
            }
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }

        // 重力
        //velocity.y += gravity * Time.deltaTime;
        Vector3 total = move + velocity;
        characterController.Move(total * Time.deltaTime);

            // アニメーション切り替え
            float animSpeed = 0f;

            if(isJump)
            {
                animSpeed = 0f;
            }
            else if (isMoving)
            {
                animSpeed = isRunning ? 1.0f : 0.5f; // Run / Walk
            }
            else
            {
                animSpeed = 0f; // Idle
            }

            animator.SetFloat("Speed", animSpeed);
    }

    private void LateUpdate()
    {
        checkTImer += Time.deltaTime;

        if (checkTImer >= 0.1) // 0.1秒ごとに判定
        {
            Vector3 delta = transform.position - lastPlayerPos;
            float speed = delta.magnitude / checkTImer;

            LastMoveVelocity = delta / checkTImer;

            // ほぼ動いていなければ停止
            IsStopped = speed < 0.05f;

            lastPlayerPos = transform.position;
            checkTImer = 0;
        }
    }

    public void Bounce(float power)
    {
        velocity.y = power;
        isJump = true ;
    }

    public void ResetVelocity()
    {
        velocity = Vector3.zero;
    }
}
