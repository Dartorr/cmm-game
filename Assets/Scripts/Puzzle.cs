using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Менеджер появления платформ: после пазла они проявляются по одной снизу вверх.
public class Puzzle : MonoBehaviour
{
    public static Puzzle I;

    void Awake()
    {
        I = this;
    }

    public void Solve()
    {
        Game.puzzleSolved = true;
        StartCoroutine(Reveal());
    }

    public IEnumerator Reveal()
    {
        var platforms = new List<PuzzlePlatform>(PuzzlePlatform.All);
        platforms.Sort((a, b) => a.transform.position.y.CompareTo(b.transform.position.y));

        foreach (var platform in platforms)
        {
            if (platform == null) continue;
            platform.gameObject.SetActive(true);
            StartCoroutine(Grow(platform));
            Sound.Beep();
            yield return new WaitForSeconds(0.25f);
        }

        Toast.Show("Указатель показывает дорогу. Поднимайся к Старцу", 4f);
    }

    static IEnumerator Grow(PuzzlePlatform platform)
    {
        Vector3 full = platform.FullScale;
        float time = 0f;
        const float duration = 0.45f;

        platform.transform.localScale = new Vector3(full.x, 0.02f, full.z);

        while (time < duration && platform != null)
        {
            time += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, time / duration);
            platform.transform.localScale = new Vector3(full.x, full.y * k, full.z);
            yield return null;
        }

        if (platform != null) platform.transform.localScale = full;
    }

    // Ленивое создание менеджера: объект в сцене не нужен.
    public static void StartPuzzle()
    {
        if (I == null)
        {
            var go = new GameObject("Puzzle");
            I = go.AddComponent<Puzzle>();
        }
        I.Solve();
    }
}
