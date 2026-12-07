using UnityEngine;

// Садовый фонарь на земле. Подбирается по E, но только после разговора с садовником.
public class Lantern : Usable
{
    public override string Hint()
    {
        return Game.lanternQuest >= 1 ? "E — поднять фонарь" : "Фонарь. Сначала стоит поговорить с садовником";
    }

    public override void Use()
    {
        if (Game.lanternQuest < 1)
        {
            Toast.Show("Сначала поговорите с садовником");
            return;
        }

        Game.hasLantern = true;
        Sound.Pickup();
        Toast.Show("Подобран фонарь");
        Destroy(gameObject);
    }
}
