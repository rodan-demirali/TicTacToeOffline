namespace TicTacToe.Models
{
    public class GameModel
    {
        public char[,] Board { get; set; }
        public char currentPlayer { get; set; }
        public string Message { get; set; }
        public bool isGameOver { get; set; }

        public GameModel()
        {
            Board = new char[3, 3];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Board[i, j] = ' ';
                }
            }
            currentPlayer = 'X';
            Message = "Player X's turn.";
            isGameOver = false;

        }

        public bool MakeMove(int row,int col)
        {
            if (isGameOver) return false;

            if (Board[row, col] == ' ')
            {
                Board[row, col] = currentPlayer;
                if(checkWin(currentPlayer))
                {
                    Message = "Player " + currentPlayer + " wins!!";
                    isGameOver = true;
                    return true;
                }
                if(isBoardFull())
                {
                    Message = "It's a draw...";
                    isGameOver = true;
                    return true;
                }
                currentPlayer = currentPlayer == 'X' ? 'O' : 'X';
                Message = "Player " + currentPlayer + "'s turn.";
                return true;

            }
            return false;
        }

        public bool checkWin(char player)
        {
            for(int i = 0; i < 3; i++)
            {
                if (
                    (Board[i, 0] == player && Board[i, 1] == player && Board[i, 2] == player) ||
                    (Board[0, i] == player && Board[1, i] == player && Board[2, i] == player)
                   )
                    return true;
            }
            if (
                (Board[0, 0] == player && Board[1, 1] == player && Board[2, 2] == player) ||
                (Board[0, 2] == player && Board[1, 1] == player && Board[2, 0] == player)
               )
                return true;

            return false;
        }

        private bool isBoardFull()
        {
            foreach(char c in Board)
            {
                if (c == ' ') return false;
            }
            return true;
        }
    }
}
