using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lesson11
{
    public class Rhombus
    {
        private int _FirstSide;
        private int _LastSide;

        public Rhombus(int firstSide, int lastSide)
        {
            _FirstSide = firstSide;

            _LastSide = lastSide;

        }
        public int GetFSide() => _FirstSide;

        public int GetLSide() => _LastSide;


        public string GetInfo()
        {
            return $"стороны трапеции: {_FirstSide},{_LastSide}.";
        }
        public int AreaRhombus() => ((GetFSide() * GetLSide()) / 2);
    }
}

