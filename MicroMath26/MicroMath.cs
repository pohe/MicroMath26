using System;
using System.Collections.Generic;
using System.Text;

namespace MicroMath26
{
    /// <summary>
    /// Denne klasse implementerer grændlæggende funktionalitet som en lommeregner
    /// </summary>
    public class MicroMath
    {
        public int Add( int a, int b)
        {
            return a + b; 
        }

        public int Subtract( int a, int b)
        {
            return a - b; 
        }

        public int Multiply(int a, int b)
        {
            return a * b;
        }
    }
}
