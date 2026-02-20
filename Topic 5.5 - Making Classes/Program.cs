using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topic_5._5___Making_Classes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Die die1;
            die1 = new Die();
            
            die1.drawRoll();
            die1.rollDie();
            die1.drawRoll();

        }
    }
}
