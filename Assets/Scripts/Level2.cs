using UnityEngine;

// Второй уровень: если игрок упал с платформ, он возвращается в начало.
public class Level2 : MonoBehaviour
{
    // Точка возврата. Выставляется при выпечке сцены и хранится в самой сцене.
    public Vector3 start = new Vector3(0f, 0.5f, 0f);

    void Update()
    {
        if (Player.I == null) return;
        if (Player.I.transform.position.y < -8f) Player.I.Teleport(start);
    }
}
