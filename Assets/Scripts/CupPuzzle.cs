using UnityEngine;

// Головоломка трёх чаш. Порядок: левая, правая, средняя.
// Ошибка гасит все чаши и начинает порядок сначала.
public class CupPuzzle : MonoBehaviour
{
    public static CupPuzzle I;

    public Cup[] cups; // 0 — левая, 1 — средняя, 2 — правая

    static readonly int[] order = { 0, 2, 1 };
    int step;

    void Awake()
    {
        I = this;
    }

    public void Activate(int index)
    {
        if (Game.cupsSolved) return;

        if (index == order[step])
        {
            cups[index].Light(true);
            step++;

            if (step >= order.Length)
            {
                Game.cupsSolved = true;
                Portal.Show();
                Sound.Portal();
                if (Hud.I != null) Hud.I.SetHint("Портал открылся");
            }
            return;
        }

        ResetCups();
        if (Hud.I != null) Hud.I.SetHint("Порядок другой: левая, правая, средняя");
    }

    void ResetCups()
    {
        step = 0;
        for (int i = 0; i < cups.Length; i++) cups[i].Light(false);
    }
}
