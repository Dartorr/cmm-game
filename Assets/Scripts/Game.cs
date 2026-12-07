using UnityEngine;
using UnityEngine.SceneManagement;

// Общее состояние партии. Просто статические поля — так дешевле всего.
public static class Game
{
    public static bool hasLantern;
    public static bool hasMarker;

    // Квест «Фонарь садовника»: 0 не взят, 1 взят, 2 сдан
    public static int lanternQuest;
    // Квест «Путь к башне»: 0 не взят, 1 взят, 2 сдан
    public static int pathQuest;
    // Разведанные точки второго квеста
    public static bool sawTower;
    public static bool pulledLever;

    public static bool gateOpen;
    public static bool passedGate;
    public static bool cupsSolved;
    public static bool puzzleSolved;
    public static bool talkedToOwner;

    public static void Reset()
    {
        hasLantern = false;
        hasMarker = false;
        lanternQuest = 0;
        pathQuest = 0;
        sawTower = false;
        pulledLever = false;
        gateOpen = false;
        passedGate = false;
        cupsSolved = false;
        puzzleSolved = false;
        talkedToOwner = false;
    }

    // Короткая строка текущего задания для трекера на экране.
    public static string QuestText()
    {
        if (SceneManager.GetActiveScene().name == "Level_02")
        {
            if (talkedToOwner) return "Вы добрались до Старца";
            if (!puzzleSolved) return "Починить указатель на стартовой площадке";
            return "Подняться к Старцу по платформам";
        }

        if (lanternQuest == 0) return "Поговорить с садовником";
        if (lanternQuest == 1 && !hasLantern) return "Фонарь садовника: найти фонарь у домов";
        if (lanternQuest == 1) return "Фонарь садовника: отнести фонарь садовнику";
        if (!passedGate) return "Пройти через калитку к башне";
        if (!cupsSolved) return "Зажечь три чаши у башни, чтобы открыть портал";
        return "Пройти через портал";
    }

    // Полный журнал заданий по клавише J.
    public static string JournalText()
    {
        string text = "ЖУРНАЛ ЗАДАНИЙ\n\n";

        if (lanternQuest == 0) text += "[ ] Фонарь садовника — не взят\n";
        else if (lanternQuest == 1) text += "[ ] Фонарь садовника — найти фонарь у домов и принести садовнику\n";
        else text += "[x] Фонарь садовника — выполнен\n";

        if (pathQuest == 0) text += "[ ] Путь к башне — не взят\n";
        else if (pathQuest == 1)
        {
            text += "[ ] Путь к башне:\n";
            text += sawTower ? "      [x] дойти до башни\n" : "      [ ] дойти до башни\n";
            text += pulledLever ? "      [x] дёрнуть рычаг у калитки\n" : "      [ ] дёрнуть рычаг у калитки\n";
            text += hasMarker ? "      [x] взять метку пути\n" : "      [ ] взять метку пути\n";
        }
        else text += "[x] Путь к башне — выполнен\n";

        text += "\n" + (cupsSolved ? "[x] Чаши зажжены — портал открыт" : "[ ] Зажечь три чаши у башни");
        return text;
    }
}
