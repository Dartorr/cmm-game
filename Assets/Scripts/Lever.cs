using UnityEngine;

// Рычаг у калитки: старый деревянный засов, цель дополнительного задания.
public class Lever : Usable
{
    Transform handle;

    void Start()
    { 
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
        else transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, -50f);
    }
 

    static void Paint(GameObject go, Color color)
    {
        var renderer = go.GetComponent<Renderer>();
        if (renderer != null) renderer.material.color = color;
    }
}
