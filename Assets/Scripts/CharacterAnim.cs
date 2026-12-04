using UnityEngine;

// Управляет анимациями персонажа: idle / walk / jump.
public class CharacterAnim : MonoBehaviour
{
    Animator animator;
    string current;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        if (animator != null) animator.applyRootMotion = false;
    }

    public void Play(string state)
    {
        if (animator == null || current == state) return;
        current = state;
        animator.Play(state, 0, 0f);
    }

    // Страховка: если клип не зациклен, перезапускаем его сами.
    void Update()
    {
        if (animator == null || current == null) return;
        if (current != "idle" && current != "walk" && current != "run") return;

        var info = animator.GetCurrentAnimatorStateInfo(0);
        if (info.normalizedTime >= 1f) animator.Play(current, 0, 0f);
    }
}
