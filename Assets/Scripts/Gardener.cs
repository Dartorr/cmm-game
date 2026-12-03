using UnityEngine;

// Садовник: выдаёт задание с фонарём, принимает его и открывает калитку.
public class Gardener : Usable
{
    public override string Hint()
    {
        return "E — поговорить";
    }

    public override void Use()
    {
        Dialogue.Ensure();

        if (Game.reputation <= -50)
        {
            Dialogue.Say("Садовник", new[] { "Убирайся с глаз. Не о чем нам говорить." });
            return;
        }

        if (Game.lanternQuest == 0) FirstTalk();
        else if (Game.lanternQuest == 1 && Game.hasLantern) HandIn();
        else if (Game.lanternQuest == 1) Dialogue.Say("Садовник", new[] { "Ищи фонарь у домов и вернись ко мне." });
        else AfterQuest();
    }

    void FirstTalk()
    {
        Dialogue.Say("Садовник", new[]
        {
            "Пропал мой фонарь. Без него ночью к калитке не пройти."
        }, Ask);
    }

    void Ask()
    {
        Dialogue.Ask("Садовник", "О чём поговорим?", new[]
        {
            "Я помогу, найду фонарь",
            "Что с калиткой?",
            "Есть новости в деревне?",
            "Может, позже"
        }, Answer);
    }

    void Answer(int choice)
    {
        if (choice == 0)
        {
            Game.lanternQuest = 1;
            Game.reputation += 5;
            if (Hud.I != null) Hud.I.SetQuest("Фонарь садовника: найти фонарь у домов и принести садовнику");
            Dialogue.Say("Садовник", new[]
            {
                "Если найдёшь фонарь — принеси мне.",
                "Ищи фонарь у домов и вернись ко мне."
            });
        }
        else if (choice == 1)
        {
            Dialogue.Say("Садовник", new[]
            {
                "Калитка ведёт к башне. Но ночью без света туда лучше не ходить.",
                "Потому и нужен фонарь."
            }, Ask);
        }
        else if (choice == 2)
        {
            Dialogue.Say("Садовник", new[]
            {
                "Говорят, книга пути лежит где-то выше, над облаками.",
                "Но сначала разберись со светом."
            }, Ask);
        }
        else
        {
            Game.reputation -= 5;
            Dialogue.Say("Садовник", new[]
            {
                "Без фонаря далеко не уйдёшь.",
                "Возвращайся, когда передумаешь."
            });
        }
    }

    void HandIn()
    {
        Dialogue.Say("Садовник", new[]
        {
            "О, это же мой фонарь! Спасибо.",
            "Теперь калитку открою — путь дальше свободен."
        }, () =>
        {
            Game.hasLantern = false;
            Game.lanternQuest = 2;
            Game.reputation += 15;
            Gate.OpenAll();
            if (Hud.I != null) Hud.I.SetQuest("Пройти через калитку к башне");
        });
    }

    void AfterQuest()
    {
        if (Game.pathQuest == 0)
        {
            Dialogue.Ask("Садовник", "Раз уж ты идешь к башне — разведай путь?", new[]
            {
                "Дай мне дело",
                "Пока нет"
            }, TakePathQuest);
        }
        else if (Game.pathQuest == 1 && Game.sawTower && Game.pulledLever && Game.hasMarker)
        {
            Game.pathQuest = 2;
            Game.reputation += 10;
            Dialogue.Say("Садовник", new[] { "Вижу, ты разведал путь. Теперь знаешь, куда идти." });
        }
        else if (Game.pathQuest == 1)
        {
            Dialogue.Say("Садовник", new[]
            {
                "Дойди до зоны у башни, дёрни рычаг у калитки и возьми метку пути рядом."
            });
        }
        else
        {
            Dialogue.Say("Садовник", new[] { "Калитка открыта — иди к башне." });
        }
    }

    void TakePathQuest(int choice)
    {
        if (choice == 0)
        {
            Game.pathQuest = 1;
            Dialogue.Say("Садовник", new[]
            {
                "Дойди до зоны у башни.",
                "Дёрни рычаг у калитки.",
                "И возьми метку пути рядом."
            });
        }
        else
        {
            Dialogue.Say("Садовник", new[] { "Как знаешь." });
        }
    }
}
