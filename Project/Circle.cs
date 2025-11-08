
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lesson11
{
    public class Circle
    {
        private int _FirstSide;

        public Circle(int firstSide)
        {
            _FirstSide = firstSide;

        }
        public int GetFSide() => _FirstSide;

        public string GetInfo()
        {
            return $"радиус круга: {_FirstSide}";
        }
        public double AreaCircle() => (GetFSide() * 2) * 3.14;
    }
}

