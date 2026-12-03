using System;
using UnityEngine;

// Ходьба, бег, прыжок и камера от третьего лица. Всё в одном скрипте.
public class Player : MonoBehaviour
{
    public static Player I;

    public float walkSpeed = 4f;
    public float runSpeed = 7.5f;
    public float jumpForce = 7.5f;
    public float gravity = 20f;
    public float mouseSensitivity = 2.5f;
    public float camDistance = 7f;

    // Время, в течение которого прыжок ещё разрешён после отрыва от земли.
    public float jumpForgiveness = 0.12f;
    // Длина луча вниз для проверки «на земле».
    public float groundRay = 0.2f;

    // Для индикатора на экране.
    public bool CanJump { get; private set; }

    CharacterController cc;
    Transform cam;
    float yaw;
    float pitch;
    float fallSpeed;
    float groundedAt = -10f;
    Usable near;

    void Awake()
    {
        I = this;
        cc = GetComponent<CharacterController>();
    }

    void Start()
    {
        cam = Camera.main != null ? Camera.main.transform : null;
        yaw = transform.eulerAngles.y;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Пока открыт диалог или пауза, игрок стоит на месте.
        if (Dialogue.IsOpen || Hud.IsPaused)
        {
            near = null;
            return;
        }

        Look();
        MoveHorizontal();
        MoveVertical();
        FollowCamera();
        FindNear();
    }

    void Look()
    {
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * mouseSensitivity, -25f, 55f);
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    void MoveHorizontal()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 move = (transform.right * h + transform.forward * v);
        if (move.sqrMagnitude > 1f) move.Normalize();

        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
        cc.Move(move * speed * Time.deltaTime);
    }

    // Прыжок и гравитация.
    // Землю проверяем лучом из-под ног: CharacterController.isGrounded обновляется
    // только когда Move реально сдвинул капсулу, поэтому при Move(0) он «слепнет».
    void MoveVertical()
    {
        bool onGround = OnGround();

        if (onGround)
        {
            groundedAt = Time.time;
            if (fallSpeed < 0f) fallSpeed = -2f;
        }

        CanJump = onGround || (Time.time - groundedAt) < jumpForgiveness;

        if (CanJump && Input.GetKeyDown(KeyCode.Space))
        {
            fallSpeed = jumpForce;
            groundedAt = -10f; // двойной прыжок запрещён
            CanJump = false;
        }

        fallSpeed -= gravity * Time.deltaTime;
        cc.Move(Vector3.up * fallSpeed * Time.deltaTime);
    }

    // Луч из точки чуть выше ступней вниз. Триггеры и собственный коллайдер игнорируем.
    bool OnGround()
    {
        Vector3 origin = transform.position + Vector3.up * 0.1f;
        var hits = Physics.RaycastAll(origin, Vector3.down, groundRay, ~0, QueryTriggerInteraction.Ignore);
        foreach (var hit in hits)
        {
            if (hit.collider == cc) continue;
            return true;
        }
        return false;
    }

    void FollowCamera()
    {
        if (cam == null) return;
        Vector3 focus = transform.position + Vector3.up * 1.9f;
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 want = focus - rot * Vector3.forward * camDistance;
        cam.position = Vector3.Lerp(cam.position, want, 12f * Time.deltaTime);
        cam.rotation = rot;
    }

    // Ищет ближайший объект для взаимодействия и показывает подсказку.
    void FindNear()
    {
        near = null;
        float best = 2.6f;
        var hits = Physics.OverlapSphere(transform.position + Vector3.up * 0.9f, best);
        foreach (var hit in hits)
        {
            var usable = hit.GetComponentInParent<Usable>();
            if (usable == null) continue;
            float dist = Vector3.Distance(transform.position, usable.transform.position);
            if (dist < best)
            {
                best = dist;
                near = usable;
            }
        }

        if (Hud.I != null) Hud.I.SetHint(near != null ? near.Hint() : "");
        if (near != null && Input.GetKeyDown(KeyCode.E)) near.Use();
    }

    // Ставит игрока в точку и сразу ставит камеру на место.
    public void Teleport(Vector3 position)
    {
        cc.enabled = false;
        transform.position = position;
        cc.enabled = true;
        fallSpeed = 0f;
        FollowCamera();
        if (cam != null)
        {
            Vector3 focus = position + Vector3.up * 1.9f;
            cam.position = focus - Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward * camDistance;
        }
    }

    // Для возврата после падения на втором уровне.
    public void RespawnAt(Vector3 position)
    {
        Teleport(position);
    }
}
