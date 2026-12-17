using UnityEngine;

// Садовый фонарь на земле. По E открывается книга с карточками, фонарь берётся
// только после того, как найдены все три пары. До разговора с садовником не трогается.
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

        LanternPuzzle.Show(gameObject);
    }
}
