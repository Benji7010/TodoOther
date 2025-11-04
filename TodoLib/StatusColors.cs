using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TodoLib
{
    public static class StatusColors
    {
        public static sRGBColor GetColor(string status)
        {
            switch (status)
            {
                case "Incomplete": return new sRGBColor(1,1,1);
                default: return new sRGBColor(0,0,0);
            }
        }
    }

    public class sRGBColor
    {
        public int Red { get; private set; }
        public int Green { get; private set; }
        public int Blue { get; private set; }

        public sRGBColor(int red, int green, int blue)
        {
            Red = red;
            Green = green;
            Blue = blue;
        }
    }
}