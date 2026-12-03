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
}
