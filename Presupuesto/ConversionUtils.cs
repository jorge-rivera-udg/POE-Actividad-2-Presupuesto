/**
 * RIVERA ANDRADE JORGE
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presupuesto
{
    internal class ConversionUtils
    {
        public static decimal StringToDecimal(string input)
        {
            decimal result;
            if (decimal.TryParse(input, out result))
            {
                return result;
            }
            else
            {
                throw new FormatException("El valor introducido no puede convertirse a numero.");
            }
        }

        public static int StringToInt(string input)
        {
            int result = 0;
            try
            {
                int.TryParse(input, out result);
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Error al convertir a entero: " + ex.Message);
            }
            return result;
        }

        public static double StringToDouble(string input)
        {
            double result = 0.0;
            try
            {
                double.TryParse(input, out result);
            }
            catch (FormatException fe)
            {
                Console.WriteLine("Error al convertir a double: " + fe.Message);
            }
            return result;
        }

        public static float StringToFloat(string input)
        {
            float result = 0.0f;
            try
            {
                float.TryParse(input, out result);
            }
            catch (FormatException fe)
            {
                Console.WriteLine("Error al convertir a float: " + fe.Message);
            }
            return result;
        }
    }
}
