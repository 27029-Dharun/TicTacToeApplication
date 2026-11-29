namespace TicTacToe.Models;

/// <summary>
/// Represents the game stats of the snake water gun game.
/// </summary>
internal class GameStats
{
    /// <summary>
    /// Gets or sets the number of wins.
    /// </summary>
    /// <value>The number of wins.</value>
    public int Wins { get; set; }

    /// <summary>
    /// Gets or sets the number of losses.
    /// </summary>
    /// <value>The number of losses.</value>
    public int Losses { get; set; }

    /// <summary>
    /// Gets or sets the points of the player.
    /// </summary>
    /// <value>The points of the player.</value>
    public int Points { get; set; }
}
