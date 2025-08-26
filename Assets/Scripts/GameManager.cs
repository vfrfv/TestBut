public class GameManager
{
    private Character _character;
    private WindowManager _windowManager;

    public GameManager(WindowManager windowManager, Character character)
    {
        _windowManager = windowManager;
        _character = character;

        _character.Health.Died += GameOver;
    }

    private void GameOver()
    {
        _windowManager.OpinWindowGameOver();
    }
}
