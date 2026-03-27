using UnityEngine;
using UnityEngine.InputSystem;

public class playerinputaction : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 7f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // 這個方法會在 Player Input 組件觸發 Move 動作時被呼叫
    public void OnMove(InputAction.CallbackContext context)
    {
        // 讀取 WASD 傳來的 Vector2 數值
        moveInput = context.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        // 只改變左右速度 (x)，保留目前的上下速度 (y)
        // 注意：如果你是用 Unity 6，請把 velocity 改成 linearVelocity
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
    }
}
