using UnityEngine;
using UnityEngine.InputSystem; // 必須引入命名空間

public class PlayerMovement : MonoBehaviour
{

    [Header("移動設定")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 12f;

    private Rigidbody2D rb; // 這裡一定要用 Rigidbody2D
    private Vector2 moveInput;

    void Start()
    {
        // 取得 2D 剛體組件
        rb = GetComponent<Rigidbody2D>();

        // 防呆檢查：如果忘記掛組件會在 Console 提醒你
        if (rb == null)
        {
            Debug.LogError("玩家物件上找不到 Rigidbody2D 組件！請手動新增。");
        }
    }

    // --- Invoke Unity Events 會呼叫的方法 ---

    public void OnMove(InputAction.CallbackContext context)
    {
        // 讀取 WASD 或搖桿數值
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        // context.started 代表按下的那一瞬間
        if (context.started)
        {
            // 注意：Unity 6 版本使用 linearVelocity，舊版請改用 velocity
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            Debug.Log("跳躍！");
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        // context.performed 代表動作已觸發
        if (context.performed)
        {
            Debug.Log("發動攻擊！");
        }
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        // 設定左右移動速度，保留 y 軸的重力速度
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
    }
}
