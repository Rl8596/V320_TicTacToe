namespace TicTacToe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Board board = new Board();
            var mark5 = board.GetCell(5);
            Console.WriteLine(mark5);
        }
    }
}
