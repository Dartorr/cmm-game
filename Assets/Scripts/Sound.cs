using UnityEngine;

// Звуки генерируются кодом: никаких аудиофайлов, никаких лицензий.
public static class Sound
{
    static AudioSource source;
    static AudioClip step;
    static AudioClip jump;
    static AudioClip pickup;
    static AudioClip beep;
    static AudioClip portal;

    static void Init()
    {
        if (source != null) return;

        var go = new GameObject("Sound");
        Object.DontDestroyOnLoad(go);
        source = go.AddComponent<AudioSource>();
        source.playOnAwake = false;

        step = Make("step", 0.07f, (t, i) =>
            (Random.value * 2f - 1f) * Mathf.Exp(-t * 55f) * 0.5f);

        jump = Make("jump", 0.16f, (t, i) =>
            Mathf.Sin(2f * Mathf.PI * (300f + 900f * t) * t) * Mathf.Exp(-t * 16f) * 0.35f);

        pickup = Make("pickup", 0.22f, (t, i) =>
            Mathf.Sin(2f * Mathf.PI * (t < 0.1f ? 880f : 1320f) * t) * Mathf.Exp(-t * 12f) * 0.3f);

        beep = Make("beep", 0.07f, (t, i) =>
            Mathf.Sin(2f * Mathf.PI * 540f * t) * Mathf.Exp(-t * 35f) * 0.25f);

        portal = Make("portal", 0.7f, (t, i) =>
            (Mathf.Sin(2f * Mathf.PI * 170f * t) + 0.5f * Mathf.Sin(2f * Mathf.PI * 255f * t)) *
            Mathf.Exp(-t * 3.5f) * 0.3f);
    }

    static AudioClip Make(string name, float seconds, System.Func<float, int, float> sample)
    {
        const int rate = 22050;
        int count = Mathf.CeilToInt(seconds * rate);
        var data = new float[count];
        for (int i = 0; i < count; i++) data[i] = Mathf.Clamp(sample(i / (float)rate, i), -1f, 1f);

        var clip = AudioClip.Create(name, count, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    static void Play(AudioClip clip, float volume)
    {
        Init();
        if (clip != null && source != null) source.PlayOneShot(clip, volume);
    }

    public static void Step() { Play(step, 0.35f); }
    public static void Jump() { Play(jump, 0.5f); }
    public static void Pickup() { Play(pickup, 0.5f); }
    public static void Beep() { Play(beep, 0.5f); }
    public static void Portal() { Play(portal, 0.7f); }
}
