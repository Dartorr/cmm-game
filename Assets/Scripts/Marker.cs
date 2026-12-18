using UnityEngine;

// Каменный знак пути: цель дополнительного задания. Слабый тёплый свет,
// чтобы его было видно с тропы.
public class Marker : Usable
{
    // Размер камня подбирается в инспекторе под конкретную модель.
    public float stoneScale = 0.9f;

    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
        BuildStone();
    }

    void Update()
    {
        transform.position = startPosition;
    }

    public override string Hint()
    {
        return "E — поднять каменный знак пути";
    }

    public override void Use()
    {
        Game.hasMarker = true;
        Sound.Pickup();
        Toast.Show("Поднят каменный знак пути");
        Destroy(gameObject);
    }

    // Камень из набора вместо жёлтого куба: модель есть в Resources/Models.
    void BuildStone()
    {
        var old = GetComponent<Renderer>();
        if (old != null) old.enabled = false;

        var model = Resources.Load<GameObject>("Models/stones");
        if (model != null)
        {
            var stone = Instantiate(model, transform);
            stone.name = "Stone";
            stone.transform.localPosition = Vector3.zero;
            stone.transform.localScale = Vector3.one * stoneScale;
        }
        else
        {
            var fallback = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            fallback.name = "Stone";
            fallback.transform.SetParent(transform, false);
            fallback.transform.localScale = new Vector3(0.6f, 0.45f, 0.6f);
            var collider = fallback.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
        }

        var lightGo = new GameObject("Glow");
        lightGo.transform.SetParent(transform, false);
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.85f, 0.55f);
        light.intensity = 0.8f;
        light.range = 4f;
    }
}
