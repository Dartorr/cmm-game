using UnityEngine;
using UnityEngine.SceneManagement;

// Арка на второй уровень. Пускает только после головоломки.
public class ArchZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<Player>() == null) return;

        if (!Game.cupsSolved)
        {
            if (Hud.I != null) Hud.I.SetHint("Сначала зажги чаши у башни");
            return;
        }

        SceneManager.LoadScene("Level_02");
    }
}
