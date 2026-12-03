using UnityEngine;
using UnityEngine.SceneManagement;

// Главное меню: новая игра и выход.
public class Menu : MonoBehaviour
{
    void Start()
    {
        // Новая игра всегда с чистого состояния.
        Game.Reset();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene("Level_01");
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }
}
