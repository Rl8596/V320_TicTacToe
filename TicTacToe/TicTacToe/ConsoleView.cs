using System;

namespace TicTacToe
{
    public class ConsoleView
    {
        public void Draw(Board board)
        {
            Console.WriteLine("+-----+-----+-----+");
            DrawRow(board, 1);
            Console.WriteLine("+-----+-----+-----+");

            DrawRow(board, 4);
            Console.WriteLine("+-----+-----+-----+");

            DrawRow(board, 7);
            Console.WriteLine("+-----+-----+-----+");
        }

        public int? ReadCellNumber(Mark mark)
        {
            Console.WriteLine($"Spieler {mark}, wähle ein Feld (1-9):");

            if (int.TryParse(Console.ReadLine(), out int number)
                && number >= 1 && number <= 9)
            {
                return number;
            }

            return null;
        }

        public void ShowMessage(string text)
        {
            Console.WriteLine(text);
        }

        private void DrawRow(Board board, int start)
        {
            string leftCell = GetCellText(board, start);
            string middleCell = GetCellText(board, start + 1);
            string rightCell = GetCellText(board, start + 2);

            Console.WriteLine($"|  {leftCell}  |  {middleCell}  |  {rightCell}  |");
        }

        private string GetCellText(Board board, int cell)
        {
            Mark cellValue = board.GetCell(cell);

            if (cellValue == Mark.Empty)
            {
                return cell.ToString();
            }

            return cellValue.ToString();
        }
    }
}