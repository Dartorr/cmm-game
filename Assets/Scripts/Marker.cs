using UnityEngine;

// Метка пути: цель дополнительного задания. Вращается и покачивается,
// чтобы её было видно издалека.
public class Marker : Usable
{
    Vector3 startPosition;
    float phase;

    void Start()
    {
        startPosition = transform.position;
        phase = Random.value * 6f;
    }

    void Update()
    {
        transform.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World);
        float bob = Mathf.Sin(Time.time * 2f + phase) * 0.12f;
        transform.position = startPosition + Vector3.up * (0.35f + bob);
    }

    public override string Hint()
    {
        return "E — взять метку пути";
    }

    public override void Use()
    {
        Game.hasMarker = true;
        Sound.Pickup();
        Toast.Show("Взята метка пути");
        Destroy(gameObject);
    }
}
