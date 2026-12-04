using UnityEngine;

// Портал в арке: показывается после головоломки, и только сквозь него идёт переход.
public class Portal : MonoBehaviour
{
    public static Portal I;

    void Awake()
    {
        I = this;

        var box = GetComponent<BoxCollider>();
        if (box == null) box = gameObject.AddComponent<BoxCollider>();
        box.enabled = true;
        box.isTrigger = true;
        // Плоскость тонкая по Z, поэтому коллайдер толще в тех же локальных единицах,
        // иначе быстрый игрок проскакивает сквозь него за один кадр.
        box.size = new Vector3(1f, 1f, 12f);
        box.center = Vector3.zero;

        gameObject.SetActive(Game.cupsSolved);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!Game.cupsSolved) return;
        if (other.GetComponentInParent<Player>() == null) return;

        Loading.Load("Level_02");
    }

    public static void Show()
    {
        if (I != null) I.gameObject.SetActive(true);
    }
}
