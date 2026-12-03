using UnityEngine;

// Рычаг у калитки: цель дополнительного задания.
public class Lever : Usable
{
    public override string Hint()
    {
        return Game.pulledLever ? "Рычаг уже опущен" : "E — дёрнуть рычаг";
    }

    public override void Use()
    {
        if (Game.pulledLever) return;
        Game.pulledLever = true;
        Sound.Beep();
        transform.rotation = Quaternion.Euler(45f, transform.eulerAngles.y, 0f);
    }
}
