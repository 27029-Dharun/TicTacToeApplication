namespace TicTacToe.Models;

/// <summary>
/// Represents a snake water gun game record.
/// </summary>
internal class SnakeWaterGunGameRecord : GameRecord
{
    /// <summary>
    /// Gets or sets the best of option.
    /// </summary>
    /// <value>The best of value.</value>
    public int BestOf { get; set; }

    /// <summary>
    /// Gets or sets the score of Player One in the game.
    /// </summary>
    /// <value>The score of Player One.</value>
    public int PlayerOneScore { get; set; }

    /// <summary>
    /// Gets or sets the score of Player Two in the game.
    /// </summary>
    /// <value>The score of Player Two.</value>
    public int PlayerTwoScore { get; set; }
}
