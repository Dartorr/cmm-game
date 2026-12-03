using UnityEngine;

// Отмечает, что игрок прошёл калитку — после этого меняется текущее задание.
public class GateZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<Player>() == null) return;
        if (Game.lanternQuest >= 2) Game.passedGate = true;
    }
}
