using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameConfig config;

    private float speed;

    public Vector2 Facing { get; private set; } = Vector2.right;

    private void Awake()
    {
        speed = config.playerSpeed;
    }

    private void Update()
    {
        Vector2 input = ReadInput();
        if (input == Vector2.zero) return;

        Facing = input.normalized;
        Vector3 position = transform.position + (Vector3)(Facing * (speed * Time.deltaTime));
        position.x = Mathf.Clamp(position.x, -config.arenaHalfSize.x, config.arenaHalfSize.x);
        position.y = Mathf.Clamp(position.y, -config.arenaHalfSize.y, config.arenaHalfSize.y);
        transform.position = position;
    }

    public void AddSpeed(float amount) => speed += amount;

    private static Vector2 ReadInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return Vector2.zero;

        Vector2 input = Vector2.zero;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input.x -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input.x += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) input.y -= 1f;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) input.y += 1f;

        return input;
    }
}
