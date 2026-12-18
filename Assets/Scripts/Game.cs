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

        // Разведка тропы идёт по шагам: рычаг, каменный знак, башня.
        if (pathQuest == 1)
        {
            if (!pulledLever) return "Дёрни деревянный рычаг у калитки";
            if (!hasMarker) return "Подними каменный знак за калиткой";
            if (!sawTower) return "Дойди до башни";
            return "Вернись к садовнику, расскажи про дорогу";
        }

        if (!cupsSolved) return "Зажечь чаши у башни: смотри на камни";
        return "Пройти через портал";
    }

    // Полный журнал заданий по клавише J.
    public static string JournalText()
    {
        string text = "";

        if (lanternQuest == 0) text += "[ ] Фонарь садовника — не взят\n";
        else if (lanternQuest == 1) text += "[ ] Фонарь садовника — найти фонарь у домов и принести садовнику\n";
        else text += "[x] Фонарь садовника — выполнен\n";

        if (pathQuest == 0) text += "[ ] Путь к башне — не взят\n";
        else if (pathQuest == 1)
        {
            text += "[ ] Путь к башне:\n";
            text += pulledLever ? "      [x] дёрнуть деревянный рычаг у калитки\n" : "      [ ] дёрнуть деревянный рычаг у калитки\n";
            text += hasMarker ? "      [x] поднять каменный знак за калиткой\n" : "      [ ] поднять каменный знак за калиткой\n";
            text += sawTower ? "      [x] дойти до башни\n" : "      [ ] дойти до башни\n";
        }
        else text += "[x] Путь к башне — выполнен\n";

        text += "\n" + (cupsSolved ? "[x] Чаши зажжены — портал открыт" : "[ ] Зажечь три чаши у башни: начинай с той, где камней меньше");
        return text;
    }
}
