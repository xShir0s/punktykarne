using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace punktykarne
{
    class Punkty
    {
        public void checkSpeed(int speed)
        {

            if (speed <= 70)
            {

                Console.WriteLine("Ok");

            }
            else
            {

                int points = (int)Math.Floor((double)(speed - 70) / 5);



                if (points >= 12)
                {

                    Console.WriteLine("License suspended");

                }
                else
                {

                    Console.WriteLine("Points {0}", points);

                }

            }

        }

        public void checkSpeedStatic(int speed)
        {
            const int speedLimit = 70;
            const int kmPerPoint = 5;


            if (speed < speedLimit + kmPerPoint)
            {



                Console.WriteLine("Ok");
                return;
            }


            int points = (int)Math.Floor((double)(speed - speedLimit) / kmPerPoint);

            if (points >= 12)
            {

                Console.WriteLine("License suspended");

            }
            else
            {

                Console.WriteLine("Points {0}", points);

            }


        }


        public void checkSpeedM(int speed)
        {
            const int speedLimit = 70;
            const int kmPerPoint = 5;
            int points = (int)Math.Floor((double)(speed - speedLimit) / kmPerPoint);

            if(points <=0)
            {
                Console.WriteLine("Ok");
                return;
            }

            if (points >= 12)
            {
                Console.WriteLine("License suspended");
            }
            else
            {
                Console.WriteLine("Points {0}", points);
            }


        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Punkty punkty = new Punkty();
            punkty.checkSpeed(50);
            punkty.checkSpeed(70);
            punkty.checkSpeed(72);
            punkty.checkSpeed(75);
            punkty.checkSpeed(77);
            punkty.checkSpeed(80);
            punkty.checkSpeed(130);
            Console.WriteLine("---------");
            punkty.checkSpeedStatic(50);
            punkty.checkSpeedStatic(70);
            punkty.checkSpeedStatic(72);
            punkty.checkSpeedStatic(75);
            punkty.checkSpeedStatic(77);
            punkty.checkSpeedStatic(80);
            punkty.checkSpeedStatic(130);
            Console.WriteLine("---------");
            punkty.checkSpeedM(50);
            punkty.checkSpeedM(70);
            punkty.checkSpeedM(72);
            punkty.checkSpeedM(75);
            punkty.checkSpeedM(77);
            punkty.checkSpeedM(80);
            punkty.checkSpeedM(130);


            }
    }
}
