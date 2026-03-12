using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_lawnMower
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {

                Console.Write("Input: ");
                string answer = Console.ReadLine();

                int XmaxValue = 0;
                int XminValue = 0;

                int YmaxValue = 0;
                int YminValue = 0;


                int up = 0;
                int down = 0;
                int right = 0;
                int left = 0;

                int xMinusKoordinate = 0;
                int xPlusKoordinate = 0;
                int y = 0;
                int x = 0;

                int startpositionX = 0;


                foreach (char c in answer)
                {
                    if(c == 'A')
                    {
                        x--;
                    }
                    if(c == 'D')
                    {
                        x++;
                    }
                    if(c == 'W')
                    {
                        y++;
                    }
                    if(c == 'S')
                    {
                        y--;
                    }

                    if (x < XminValue)
                    {
                        XminValue = x;
                    }

                    if (x > XmaxValue)
                    {
                        XmaxValue = x;
                    }

                    if (y < YminValue)
                    {
                        YminValue = y;
                    }

                    if (y > YmaxValue)
                    {
                        YmaxValue = y;
                    }
                }

                int breite = XmaxValue - XminValue + 1;
                int length = YmaxValue - YminValue + 1;

                Console.WriteLine($"X: {breite}, Y: {length}");
            }
        }
    }
}
