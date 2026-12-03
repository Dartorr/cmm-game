using UnityEngine;

// Учебный меч: поднимается по E, добавляет атаку в характеристиках.
public class Sword : Usable
{
    public override string Hint()
    {
        return "E — поднять меч";
    }

    public override void Use()
    {
        Game.hasSword = true;
        Game.attack += 5;
        Destroy(gameObject);
    }
}
