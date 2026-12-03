using UnityEngine;

// Зона у башни: игрок дошёл, цель задания закрыта.
public class TowerZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<Player>() != null) Game.sawTower = true;
    }
}
