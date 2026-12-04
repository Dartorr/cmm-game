using UnityEngine;

// Калитка на дороге к башне. Открывается после сдачи фонаря: створка
// поворачивается на -120 градусов, коллайдер перестаёт мешать.
public class Gate : MonoBehaviour
{
    static Gate instance;

    void Awake()
    {
        instance = this;
        if (Game.gateOpen) OpenSilently();
    }

    public static void OpenAll()
    {
        if (instance != null) instance.OpenSilently();
        Game.gateOpen = true;
    }

    void OpenSilently()
    {
        var box = GetComponent<BoxCollider>();
        if (box != null) box.enabled = false;

        // Створка — дочерний объект gate, если он есть; иначе крутим весь объект.
        var leaf = transform.Find("gate");
        var target = leaf != null ? leaf : transform;
        target.Rotate(0f, -120f, 0f, Space.World);
    }
}
