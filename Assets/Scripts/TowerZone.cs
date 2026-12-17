using UnityEngine;

// Зона у башни: игрок дошёл, цель задания закрыта.
public class TowerZone : MonoBehaviour
{
    void Awake()
    {
        // В сцене коробка стоит низко, ниже площадки с чашами: поднимаем её вверх,
        // чтобы она накрывала и площадку, и подъём к башне.
        var box = GetComponent<BoxCollider>();
        if (box != null)
        {
            box.size = new Vector3(Mathf.Max(box.size.x, 14f), 34f, Mathf.Max(box.size.z, 14f));
            box.center = new Vector3(box.center.x, 14f, box.center.z);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<Player>() != null) Game.sawTower = true;
    }

    void OnTriggerStay(Collider other)
    {
        if (other.GetComponentInParent<Player>() != null) Game.sawTower = true;
    }
}
