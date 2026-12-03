using UnityEngine;

// Метка пути: цель дополнительного задания.
public class Marker : Usable
{
    public override string Hint()
    {
        return "E — взять метку пути";
    }

    public override void Use()
    {
        Game.hasMarker = true;
        Sound.Pickup();
        Destroy(gameObject);
    }
}
