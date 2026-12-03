using UnityEngine;

// Второй уровень: если игрок упал с платформ, он возвращается в начало.
public class Level2 : MonoBehaviour
{
    public static Vector3 start;

    void Update()
    {
        if (Player.I == null) return;
        if (Player.I.transform.position.y < -8f) Player.I.Teleport(start);
    }
}
