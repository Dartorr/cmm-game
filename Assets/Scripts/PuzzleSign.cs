using UnityEngine;

// Указатель на стартовой площадке второго уровня. Открывает пазл обложки.
public class PuzzleSign : Usable
{
    public override string Hint()
    {
        if (Game.puzzleSolved) return "Указатель собран";
        return "E — осмотреть сломанный указатель";
    }

    public override void Use()
    {
        if (Game.puzzleSolved)
        {
            Toast.Show("Указатель уже собран");
            return;
        }
        CoverPuzzle.Show();
    }
}
