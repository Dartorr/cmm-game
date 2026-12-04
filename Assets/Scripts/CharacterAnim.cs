using UnityEngine;

// Проигрывает анимации персонажа: idle / walk / jump.
// Клипы приходят ссылками из редактора, а компонент Animation собирается
// в рантайме — так модель не зависит от того, что успел сгенерировать импортер.
public class CharacterAnim : MonoBehaviour
{
    public string defaultState = "idle";
    public AnimationClip[] clips;

    Animation legacy;
    Animator animator;
    string current;

    void Awake()
    {
        legacy = GetComponentInChildren<Animation>();
        animator = GetComponentInChildren<Animator>();

        if (animator != null)
        {
            animator.applyRootMotion = false;
            return;
        }

        if (legacy == null && clips != null && clips.Length > 0)
        {
            var target = transform.childCount > 0 ? transform.GetChild(0) : transform;
            legacy = target.gameObject.AddComponent<Animation>();

            foreach (var clip in clips)
            {
                if (clip == null) continue;
                clip.wrapMode = (clip.name == "idle" || clip.name == "walk") ? WrapMode.Loop : WrapMode.Clamp;
                legacy.AddClip(clip, clip.name);
            }

            legacy.playAutomatically = false;
            legacy.cullingType = AnimationCullingType.AlwaysAnimate;
        }
    }

    void Start()
    {
        if (!string.IsNullOrEmpty(defaultState)) Play(defaultState);
    }

    public void Play(string state)
    {
        if (current == state) return;
        current = state;

        if (legacy != null)
        {
            if (legacy.GetClip(state) != null) legacy.CrossFade(state, 0.1f);
            return;
        }

        if (animator != null) animator.Play(state, 0, 0f);
    }
}
