using UnityEngine;

// Проигрывает анимации персонажа: idle / walk / jump.
// Основной путь — Mecanim (Animator), legacy оставлен как запасной.
public class CharacterAnim : MonoBehaviour
{
    public string defaultState = "idle";

    Animator animator;
    Animation legacy;
    string current;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        if (animator != null) animator.applyRootMotion = false;
        else legacy = GetComponentInChildren<Animation>();
    }

    void Start()
    {
        if (!string.IsNullOrEmpty(defaultState)) Play(defaultState);
    }

    public void Play(string state)
    {
        if (current == state) return;
        current = state;

        if (animator != null)
        {
            animator.Play(state, 0, 0f);
            return;
        }

        if (legacy != null && legacy.GetClip(state) != null) legacy.CrossFade(state, 0.1f);
    }
}
