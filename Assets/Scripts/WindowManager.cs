using UnityEngine;
using UnityEngine.UI;

public class WindowManager
{
    private Image _windowGameOver;

    public WindowManager(Image windowGameOver)
    {
        _windowGameOver = windowGameOver;
    }

    public void OpinWindowGameOver()
    {
        _windowGameOver.gameObject.SetActive(true);
        Time.timeScale = 0;
    }
}
