using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    public class Board
    {
        private readonly Mark[] cells = new Mark[9]; 
        public Mark GetCell(int cell)
        {
            if (cell < 0 || cell > 9)
            {
                throw new ArgumentOutOfRangeException(nameof(cell));
            }
            return cells[cell -1];
        }


        public bool TryPlaceMark(int cell, Mark mark)
        {
           
            if (cell < 1 || cell > 9)
            {
                return false;
            }

           
            if (mark != Mark.X && mark != Mark.O)
            {
                return false;
            }

            
            int index = cell - 1;
            if (cells[index] != Mark.Empty)
            {
                return false;
            }

            
            cells[index] = mark;
            return true;
        }

    }
    
}
