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
            "Теперь калитку открою — путь дальше свободен.",
            "И запомни: чаши у башни зажигай по камням. Смотри на камни."
        }, () =>
        {
            Game.hasLantern = false;
            Game.lanternQuest = 2;
            Gate.OpenAll();
            AskPath();
        });
    }

    // Разведку тропы предлагаем в том же разговоре, где открылась калитка.
    void AskPath()
    {
        if (Game.pathQuest != 0) return;

        Dialogue.Ask("Садовник", "Раз уж идёшь к башне — разведай тропу? Я когда-то ставил там знаки, они заросли.", new[]
        {
            "Хорошо, что искать?",
            "Пойду сразу к башне"
        }, TakePathQuest);
    }

    void AfterQuest()
    {
        if (Game.pathQuest == 1)
        {
            string missing = MissingStep();
            if (missing == null)
            {
                Game.pathQuest = 2;
                Dialogue.Say("Садовник", new[] { "Вижу, ты разведал тропу. Теперь знаешь, куда идти." });
            }
            else
            {
                Dialogue.Say("Садовник", new[] { missing });
            }
        }
        else if (Game.pathQuest == 0)
        {
            AskPath();
        }
        else
        {
            Dialogue.Say("Садовник", new[] { "Калитка открыта — зажги чаши у башни, они открывают портал. Смотри на камни у чаш." });
        }
    }

    // Одна конкретная фраза о том, чего не хватает для отчёта.
    static string MissingStep()
    {
        if (!Game.pulledLever) return "Рычаг у калитки ещё не дёрнут — дёрни его на тропе.";
        if (!Game.hasMarker) return "Каменный знак пути остался за калиткой — подними его.";
        if (!Game.sawTower) return "До башни не дошёл. Сходи и посмотри, где она.";
        return null;
    }

    void TakePathQuest(int choice)
    {
        if (choice == 0)
        {
            Game.pathQuest = 1;
            Dialogue.Say("Садовник", new[]
            {
                "Дёрни деревянный рычаг у калитки — это старый засов.",
                "Подними каменный знак пути за калиткой.",
                "Дойди до башни и вернись сказать, что дорогу нашёл."
            });
        }
        else
        {
            Dialogue.Say("Садовник", new[] { "Как знаешь. Тогда рычаг и камень можно не трогать." });
        }
    }
}
