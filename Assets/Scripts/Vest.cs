using UnityEngine;

// Кожаный жилет: поднимается по E, добавляет защиту.
public class Vest : Usable
{
    public override string Hint()
    {
        return "E — поднять жилет";
    }

    public override void Use()
    {
        Game.hasVest = true;
        Game.defense += 5;
        Destroy(gameObject);
    }
}
