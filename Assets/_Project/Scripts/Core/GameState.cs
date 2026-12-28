
namespace AhmedabadLife.Core
{
    /// <summary>High-level state of the whole game. GameManager owns transitions.</summary>
    public enum GameState
    {
        Boot,
        MainMenu,
        Loading,
        Playing,
        Paused
    }
}
