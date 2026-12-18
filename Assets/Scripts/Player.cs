using System;
using UnityEngine;

// Ходьба, бег, прыжок и камера от третьего лица. Всё в одном скрипте.
public class Player : MonoBehaviour
{
    public static Player I;

    public float walkSpeed = 4f;
    public float runSpeed = 7.5f;
    public float jumpForce = 12f;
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
    float lastMouseMove = -10f;
    Usable near;

    // Для покачивания модели и звука шагов.
    Transform model;
    Vector3 modelBase;
    float bobTime;
    float stepTimer;
    float moving01;

    // Готовые клипы анимации, если модель их содержит.
    CharacterAnim anim;

    // В воздухе ли игрок: по этому флагу выбирается клип прыжка.
    public bool Airborne { get; private set; }

    void Awake()
    {
        I = this;
        cc = GetComponent<CharacterController>();
        anim = GetComponent<CharacterAnim>();
    }

    void Start()
    {
        cam = Camera.main != null ? Camera.main.transform : null;
        yaw = transform.eulerAngles.y;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (transform.childCount > 0)
        {
            model = transform.GetChild(0);
            modelBase = model.localPosition;
        }
    }

    void Update()
    {
        // Пока открыт диалог, пауза, книга или окно управления — игрок стоит.
        if (Dialogue.IsOpen || Hud.IsPaused || Intro.IsOpen || Controls.IsOpen || CoverPuzzle.IsOpen || LanternPuzzle.IsOpen)
        {
            near = null;
            return;
        }

        Look();
        MoveHorizontal();
        MoveVertical();
        Animate();
        Footsteps();
        FollowCamera();
        FindNear();
    }

    // Управление камерой мышью. Персонаж при этом поворачивается по направлению
    // движения (см. MoveHorizontal), а не вместе с камерой.
    void Look()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        if (Mathf.Abs(mouseX) > 0.01f || Mathf.Abs(mouseY) > 0.01f) lastMouseMove = Time.time;

        yaw += mouseX * mouseSensitivity;
        pitch = Mathf.Clamp(pitch - mouseY * mouseSensitivity, -25f, 55f);
    }

    // Движение относительно камеры: W — от камеры вперёд. Герой плавно
    // разворачивается туда, куда идёт. Камера сама подтягивается за спину.
    void MoveHorizontal()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 forward = cam != null
            ? Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized
            : transform.forward;
        Vector3 right = Vector3.Cross(Vector3.up, forward);

        Vector3 move = forward * v + right * h;
        if (move.sqrMagnitude > 1f) move.Normalize();

        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
        cc.Move(move * speed * Time.deltaTime);

        moving01 = move.magnitude * (speed / runSpeed);

        if (move.sqrMagnitude > 0.0025f)
        {
            Quaternion target = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, 12f * Time.deltaTime);
        }

        // Если мышь давно не трогали — камера медленно встаёт за спину.
        if (moving01 > 0.1f && Time.time - lastMouseMove > 1.2f)
        {
            yaw = Mathf.LerpAngle(yaw, transform.eulerAngles.y, 2.5f * Time.deltaTime);
        }
    }

    // Анимация: либо готовые клипы, либо простое покачивание, если клипов нет.
    void Animate()
    {
        if (anim != null)
        {
            if (Airborne) anim.Play("jump");
            else if (moving01 > 0.1f) anim.Play("walk");
            else anim.Play("idle");
            return;
        }

        if (model == null) return;

        float amount = Mathf.Clamp01(moving01 * 1.5f);
        if (amount > 0.05f) bobTime += Time.deltaTime * 11f;

        float lift = Mathf.Abs(Mathf.Sin(bobTime)) * 0.09f * amount;
        float roll = Mathf.Sin(bobTime) * 8f * amount;

        model.localPosition = modelBase + Vector3.up * lift;
        model.localRotation = Quaternion.Euler(0f, 0f, roll);
    }

    // Шаги: короткий звук через равные промежутки, только когда идём по земле.
    void Footsteps()
    {
        if (CanJump && moving01 > 0.1f)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                Sound.Step();
                stepTimer = Mathf.Lerp(0.45f, 0.28f, Mathf.Clamp01(moving01));
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }

    // Прыжок и гравитация.
    // Землю проверяем лучом из-под ног: CharacterController.isGrounded обновляется
    // только когда Move реально сдвинул капсулу, поэтому при Move(0) он «слепнет».
    void MoveVertical()
    {
        bool onGround = OnGround();
        Airborne = !onGround;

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
            Sound.Jump();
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
        Vector3 dir = rot * Vector3.back;

        // Камера не проваливается в стены: если на пути препятствие, она подъезжает ближе.
        float distance = camDistance;
        var hits = Physics.RaycastAll(focus, dir, camDistance, ~0, QueryTriggerInteraction.Ignore);
        foreach (var hit in hits)
        {
            if (hit.collider == cc) continue;
            if (hit.distance < distance) distance = hit.distance;
        }
        distance = Mathf.Max(0.9f, distance - 0.25f);

        Vector3 want = focus + dir * distance;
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
