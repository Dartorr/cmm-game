using UnityEngine;

// Головоломка трёх чаш. Порядок: левая, правая, средняя.
// Ошибка гасит все чаши и начинает порядок сначала.
public class CupPuzzle : MonoBehaviour
{
    public static CupPuzzle I;

    public Cup[] cups; // 0 — левая, 1 — средняя, 2 — правая

    static readonly int[] order = { 0, 2, 1 };
    int step;

    void Awake()
    {
        I = this;
    }

    void Start()
    {
        BuildStones();
    }

    // Небольшие камни у чаш — подсказка порядка: слева один, в середине три, справа два.
    void BuildStones()
    {
        int[] counts = { 1, 3, 2 };

        for (int i = 0; i < cups.Length; i++)
        {
            if (cups[i] == null) continue;
            int index = Mathf.Clamp(cups[i].index, 0, counts.Length - 1);
            PlaceStones(cups[i].transform, counts[index]);
        }
    }

    void PlaceStones(Transform cup, int count)
    {
        // Кладём перед чашей — со стороны подхода от калитки.
        Vector3 basePoint = cup.position + Vector3.left * 0.8f;

        RaycastHit hit;
        if (Physics.Raycast(basePoint + Vector3.up * 0.3f, Vector3.down, out hit, 4f, ~0, QueryTriggerInteraction.Ignore))
        {
            basePoint = hit.point + Vector3.up * 0.06f;
        }

        for (int k = 0; k < count; k++)
        {
            float offset = (k - (count - 1) * 0.5f) * 0.32f;
            Vector3 position = basePoint + Vector3.forward * offset;
            Pebble(position, Random.Range(0.85f, 1.2f));
        }
    }

    static void Pebble(Vector3 position, float scale)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Pebble";

        var collider = go.GetComponent<Collider>();
        if (collider != null) Destroy(collider);

        go.transform.position = position;
        go.transform.rotation = Quaternion.Euler(Random.Range(-15f, 15f), Random.Range(0f, 360f), Random.Range(-15f, 15f));
        go.transform.localScale = new Vector3(0.24f, 0.16f, 0.2f) * scale;

        var renderer = go.GetComponent<Renderer>();
        if (renderer != null) renderer.material.color = new Color(0.55f, 0.52f, 0.47f);
    }

    public void Activate(int index)
    {
        if (Game.cupsSolved) return;

        if (index == order[step])
        {
            cups[index].Light(true);
            step++;

            if (step >= order.Length)
            {
                Game.cupsSolved = true;
                Portal.Show();
                Sound.Portal();
                Toast.Show("Портал открылся");
            }
            return;
        }

        ResetCups();
        Toast.Show("Не тот порядок, посчитай камни");
    }

    void ResetCups()
    {
        step = 0;
        for (int i = 0; i < cups.Length; i++) cups[i].Light(false);
    }
}
