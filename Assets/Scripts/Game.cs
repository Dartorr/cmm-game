using UnityEngine;

// Общее состояние партии. Просто статические поля — так дешевле всего.
public static class Game
{
    public static int reputation;      // -100..100
    public static int attack;          // характеристика с мечом
    public static int defense;         // характеристика с жилетом

    public static bool hasLantern;
    public static bool hasSword;
    public static bool hasVest;
    public static bool hasMarker;

    // Квест «Фонарь садовника»: 0 не взят, 1 взят, 2 сдан
    public static int lanternQuest;
    // Квест «Путь к башне»: 0 не взят, 1 взят, 2 сдан
    public static int pathQuest;
    // Разведанные точки второго квеста
    public static bool sawTower;
    public static bool pulledLever;

    public static bool cupsSolved;
    public static bool gateOpen;

    public static void Reset()
    {
        reputation = 0; attack = 0; defense = 0;
        hasLantern = false; hasSword = false; hasVest = false; hasMarker = false;
        lanternQuest = 0; pathQuest = 0;
        sawTower = false; pulledLever = false;
        cupsSolved = false; gateOpen = false;
    }

    public static string ReputationRank()
    {
        if (reputation <= -50) return "Ненависть";
        if (reputation < 0) return "Неприязнь";
        if (reputation < 50) return "Нейтралитет";
        return "Уважение";
    }

    public static string EquipmentText()
    {
        string text = "";
        if (hasSword) text += "учебный меч ";
        if (hasVest) text += "кожаный жилет ";
        if (hasLantern) text += "фонарь ";
        if (hasMarker) text += "метка пути ";
        return text.Trim();
    }

    // Короткая строка текущего задания для трекера на экране.
    public static string QuestText()
    {
        if (lanternQuest == 0) return "Поговорить с садовником";
        if (lanternQuest == 1 && !hasLantern) return "Фонарь садовника: найти фонарь у домов";
        if (lanternQuest == 1) return "Фонарь садовника: отнести фонарь садовнику";
        if (pathQuest == 1) return "Путь к башне: разведать дорогу";
        return "Пройти через калитку к башне";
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

        text += "\nРепутация: " + reputation + " (" + ReputationRank() + ")";
        return text;
    }
}
