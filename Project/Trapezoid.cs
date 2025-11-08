
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lesson11
{
    public class Trapezoid
    {
        private int _FirstSide;
        private int _LastSide;
        private int _SecondSide;



        public Trapezoid(int firstSide, int secondSide, int lastSide)
        {
            _FirstSide = firstSide;
            _SecondSide = secondSide;
            _LastSide = lastSide;

        }
        public int GetFSide() => _FirstSide;
        public int GetSSide() => _SecondSide;
        public int GetLSide() => _LastSide;


        public string GetInfo()
        {
            return $"Стороны трапеции: {_FirstSide},{_SecondSide},{_LastSide}.";
        }
        public int AreaSq() => ((GetFSide() * GetSSide()) / 2) * GetLSide();
    }
}

