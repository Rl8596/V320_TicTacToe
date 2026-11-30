namespace TicTacToe.tests
{
    [TestClass]
    public sealed class BoardTests 
    {
        [TestMethod]
        public void NewBoard_CenterIsEmpty()
        {
            Board board = new Board();
            var centerCell = board.GetCell(5);
            Assert.AreEqual(Mark.Empty, centerCell);
        }

        [TestMethod]
        public void TryPlaceMark_EmptyCell_StoresX()
        {
            Board board = new Board();
            var placed = board.TryPlaceMark(5, Mark.X);
            Assert.IsTrue(placed);

            var centerCell = board.GetCell(5);
            Assert.AreEqual(Mark.Empty, centerCell);

        }
    }
}
