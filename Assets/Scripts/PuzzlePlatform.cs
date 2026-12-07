using System.Collections.Generic;
using UnityEngine;

// Платформа, которая спрятана, пока не решён пазл. Регистрируется в общем списке
// до того, как спрятаться, чтобы менеджер мог её потом показать.
public class PuzzlePlatform : MonoBehaviour
{
    public static readonly List<PuzzlePlatform> All = new List<PuzzlePlatform>();

    public Vector3 FullScale { get; private set; }

    void Awake()
    {
        FullScale = transform.localScale;
        All.Add(this);

        if (!Game.puzzleSolved) gameObject.SetActive(false);
    }
}
