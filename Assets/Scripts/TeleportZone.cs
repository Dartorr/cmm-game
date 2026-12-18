using UnityEngine;

// Зона-телепорт: когда игрок заходит в триггер, его переносит в точку target.
// Оба объекта расставляются руками в сцене: коллайдер-триггер на зоне и пустышка на точке.
public class TeleportZone : MonoBehaviour
{
    public Transform target;

    void OnTriggerEnter(Collider other)
    {
        if (target == null) return;
        var player = other.GetComponentInParent<Player>();
        if (player == null) return;
        player.Teleport(target.position);
    }

    void OnDrawGizmos()
    {
        var box = GetComponent<BoxCollider>();
        if (box != null)
        {
            Gizmos.color = new Color(0.2f, 0.7f, 1f, 0.25f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(box.center, box.size);
        }

        if (target != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, target.position);
            Gizmos.DrawWireSphere(target.position, 0.6f);
        }
    }
}
