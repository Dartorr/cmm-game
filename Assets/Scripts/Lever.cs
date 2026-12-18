using UnityEngine;

// Рычаг у калитки: старый деревянный засов, цель дополнительного задания.
public class Lever : Usable
{
    Transform handle;

    void Start()
    {
        BuildHandle();
    }

    public override string Hint()
    {
        return Game.pulledLever ? "Рычаг уже опущен" : "E — дёрнуть рычаг на тропе";
    }

    public override void Use()
    {
        if (Game.pulledLever) return;
        Game.pulledLever = true;
        Sound.Beep();

        if (handle != null) handle.localRotation = Quaternion.Euler(45f, 0f, 0f);
        else transform.rotation = Quaternion.Euler(45f, transform.eulerAngles.y, 0f);
    }

    // Деревянный столб с ручкой вместо тёмной палки-примитива из сцены.
    void BuildHandle()
    {
        var old = GetComponent<Renderer>();
        if (old != null) old.enabled = false;

        var wood = new Color(0.42f, 0.28f, 0.16f);
        var light = new Color(0.58f, 0.40f, 0.22f);

        var post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        post.name = "Post";
        post.transform.SetParent(transform, false);
        post.transform.localScale = new Vector3(0.18f, 0.8f, 0.18f);
        post.transform.localPosition = new Vector3(0f, 0.3f, 0f);
        Paint(post, wood);
        var postCollider = post.GetComponent<Collider>();
        if (postCollider != null) Destroy(postCollider);

        var pivot = new GameObject("HandlePivot");
        pivot.transform.SetParent(transform, false);
        pivot.transform.localPosition = new Vector3(0f, 1.05f, 0f);
        handle = pivot.transform;

        var bar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        bar.name = "Handle";
        bar.transform.SetParent(pivot.transform, false);
        bar.transform.localScale = new Vector3(0.09f, 0.45f, 0.09f);
        bar.transform.localRotation = Quaternion.Euler(0f, 0f, 80f);
        bar.transform.localPosition = new Vector3(0.3f, 0f, 0f);
        Paint(bar, light);
        var barCollider = bar.GetComponent<Collider>();
        if (barCollider != null) Destroy(barCollider);
    }

    static void Paint(GameObject go, Color color)
    {
        var renderer = go.GetComponent<Renderer>();
        if (renderer != null) renderer.material.color = color;
    }
}
