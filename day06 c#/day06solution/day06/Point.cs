using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day06
{
    #region problems 03
    public struct Point
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Point(int x, int y)
        {
            //X = xValue;
            //Y = 0;
            X = x;
            Y = y;

        }

        //public Point(int xValue, int yValue)
        //{
        //    X = xValue;
        //    Y = yValue;
        //}

        //public override string ToString() => $"({X}, {Y})";
        public override string ToString()
        {
            return $"Point Coordinates: [X = {X}, Y = {Y}]";
        } 
        #endregion

    }
}
