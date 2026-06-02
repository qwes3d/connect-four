namespace ConnectFour;

public class GameState
{
    public enum WinState
    {
        NoWinner,
        Player1_Wins,
        Player2_Wins,
        Tie
    }

    private readonly byte[,] board = new byte[6, 7];

    public byte PlayerTurn { get; private set; } = 1;
    public int CurrentTurn { get; private set; }

    public void ResetBoard()
    {
        Array.Clear(board, 0, board.Length);
        PlayerTurn = 1;
        CurrentTurn = 0;
    }

    public byte PlayPiece(byte col)
    {
        for (byte row = 6; row > 0; row--)
        {
            if (board[row - 1, col] == 0)
            {
                board[row - 1, col] = PlayerTurn;

                CurrentTurn++;

                PlayerTurn = (byte)(PlayerTurn == 1 ? 2 : 1);

                return (byte)(row - 1);
            }
        }

        throw new ArgumentException("This column is full.");
    }

    public WinState CheckForWin()
    {
        for (int row = 0; row < 6; row++)
        {
            for (int col = 0; col < 7; col++)
            {
                byte player = board[row, col];

                if (player == 0)
                    continue;

                if (CheckDirection(row, col, 0, 1, player) ||
                    CheckDirection(row, col, 1, 0, player) ||
                    CheckDirection(row, col, 1, 1, player) ||
                    CheckDirection(row, col, 1, -1, player))
                {
                    return player == 1
                        ? WinState.Player1_Wins
                        : WinState.Player2_Wins;
                }
            }
        }

        if (CurrentTurn >= 42)
            return WinState.Tie;

        return WinState.NoWinner;
    }

    private bool CheckDirection(
        int row,
        int col,
        int rowStep,
        int colStep,
        byte player)
    {
        for (int i = 1; i < 4; i++)
        {
            int r = row + rowStep * i;
            int c = col + colStep * i;

            if (r < 0 || r >= 6 || c < 0 || c >= 7)
                return false;

            if (board[r, c] != player)
                return false;
        }

        return true;
    }
}