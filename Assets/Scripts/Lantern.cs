using UnityEngine;

// Садовый фонарь на земле. Подбирается по E.
public class Lantern : Usable
{
    public override string Hint()
    {
        return "E — поднять фонарь";
    }

    public override void Use()
    {
        Game.hasLantern = true;
        Sound.Pickup();
        if (Hud.I != null)
        {
            Hud.I.SetHint("Фонарь подобран");
            Hud.I.SetQuest("Отнести фонарь садовнику");
        }
        Destroy(gameObject);
    }
}
