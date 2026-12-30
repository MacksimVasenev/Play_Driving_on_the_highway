using UnityEngine;
using UnityEngine.SceneManagement;

public class GameB : MonoBehaviour
{
    private bool gameover = false;
    private int _itemCollected = 0;
    private int _playerHP = 1;
    public AudioSource _music;
    private int _mainmenu = 0;

    public int Items
    {
        get { return _itemCollected; }
        set { _itemCollected = value; }
    }
    public int HP
    {
        get { return _playerHP; }
        set
        {
            _playerHP = value;

            if (_playerHP <= 0)
            {
                gameover = true;
                Time.timeScale = 0;
                _music.Stop();
            }
        }
    }

    public void RestartLevel2()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(_mainmenu);
        }
    }

    public void Update()
    {
        RestartLevel2();
    }

    public static void RestartLevel1()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1.0f;
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(20, 20, 250, 25), $"Кол-во подобранных предметов: {_itemCollected}");
        GUI.Box(new Rect(20, 50, 400, 25), "Подсказка: Для выхода обратно в меню нажмите Escape (Esc)");

        if (gameover)
        {
            if (GUI.Button(new Rect(Screen.width / 2 - 100, Screen.height / 2 - 50, 200, 100), "Вы проиграли!"))
            {
                RestartLevel1();
            }
        }
    }
}
