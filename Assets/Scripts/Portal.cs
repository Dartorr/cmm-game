using UnityEngine;

// Синяя полупрозрачная плоскость в арке. Появляется, когда чаши зажжены.
public class Portal : MonoBehaviour
{
    public static Portal I;

    void Awake()
    {
        I = this;
        gameObject.SetActive(Game.cupsSolved);
    }

    public static void Show()
    {
        if (I != null) I.gameObject.SetActive(true);
    }
}
