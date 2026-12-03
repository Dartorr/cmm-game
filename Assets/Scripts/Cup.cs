using UnityEngine;

// Чаша головоломки: зажигается по E в правильном порядке.
public class Cup : Usable
{
    public int index;
    public GameObject flame;

    public override string Hint()
    {
        return Game.cupsSolved ? "" : "E — зажечь чашу";
    }

    public override void Use()
    {
        if (CupPuzzle.I != null) CupPuzzle.I.Activate(index);
    }

    public void Light(bool on)
    {
        if (flame != null) flame.SetActive(on);
    }
}
