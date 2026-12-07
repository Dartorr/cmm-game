using UnityEngine;

// Старец: финальный диалог и титры.
public class Owner : Usable
{
    public override string Hint()
    {
        return "E — поговорить со Старцем";
    }

    public override void Use()
    {
        Dialogue.Ensure();
        Dialogue.Say("Старец", new[] { "Ты дошёл. Что было по дороге?" }, Ask);
    }

    void Ask()
    {
        Dialogue.Ask("Старец", "Что было по дороге?", new[]
        {
            "Я помог садовнику",
            "Я просто шёл к вам"
        }, Answer);
    }

    void Answer(int choice)
    {
        Game.talkedToOwner = true;

        if (choice == 0)
        {
            Dialogue.Say("Старец", new[]
            {
                "Вот и книга. Ты вернул её мне.",
                "Дар нельзя положить в книгу. Ты уже нёс его — когда помог другому.",
                "Иди дальше своим путём."
            }, Credits.Show);
        }
        else
        {
            Dialogue.Say("Старец", new[]
            {
                "Вот и книга. Ты вернул её мне.",
                "Дар нельзя положить в книгу. Его несут, когда помогают другим.",
                "Иди дальше своим путём."
            }, Credits.Show);
        }
    }
}
