using UnityEngine;

// Калитка на дороге к башне. Открывается после сдачи фонаря.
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
        transform.position += Vector3.up * 3.5f;
    }
}
