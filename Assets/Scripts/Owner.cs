using UnityEngine;

// Хозяин книги: финальный диалог и титры.
public class Owner : Usable
{
    public override string Hint()
    {
        return "E — поговорить";
    }

    public override void Use()
    {
        Dialogue.Ensure();
        Dialogue.Say("Хозяин книги", new[] { "Ты дошёл. Что было по дороге?" }, Ask);
    }

    void Ask()
    {
        Dialogue.Ask("Хозяин книги", "Что было по дороге?", new[]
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
            Dialogue.Say("Хозяин книги", new[]
            {
                "Дар нельзя положить в книгу.",
                "Ты уже нёс его — когда помог другому.",
                "Иди дальше своим путём."
            }, Credits.Show);
        }
        else
        {
            Dialogue.Say("Хозяин книги", new[]
            {
                "Дар нельзя положить в книгу.",
                "Его несут, когда помогают другим.",
                "Иди дальше своим путём."
            }, Credits.Show);
        }
    }
}
