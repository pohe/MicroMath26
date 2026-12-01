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


        /// <summary>
        /// Denne method udfører multiplikation af to tal
        /// </summary>
        /// <param name="a">Det ene tal der skal multipliceres</param>
        /// <param name="b">Det andet tal der skal multipliceres</param>
        /// <returns></returns>
        public int Multiply(int a, int b)
        {
            return a * b;
        }

        public int Divide(int a, int b)
        {
            return a / b;
        }
    }
}
