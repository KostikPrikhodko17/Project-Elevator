using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Training
{
    class Elevator
    {
        private int currentFloor = 1; 
        
        public int CurrentFloor
        {
            get { return currentFloor; }
            set { currentFloor = value; }
        }

        public void CheckFloor(int userFloor) // Проверка. Движение лифта до пользователя вверх или вниз.
        {
            if (currentFloor < userFloor)
            {
                UpwardMovement(currentFloor, userFloor, "\nВойдите в лифт...");
            }
            else if (currentFloor > userFloor)
            {
                DownwardMovement(currentFloor, userFloor, "\nВойдите в лифт...");
            }
            if (currentFloor == userFloor)
            {
                Console.WriteLine($"{userFloor} этаж...\nВойдите в лифт...");
            }
            currentFloor = userFloor;
        }

        public void CheckFloor2(int needFloor) // Проверка. Движение до нужного этажа вверх или вниз.
        {
            if (currentFloor < needFloor)
            {
                UpwardMovement(currentFloor, needFloor, "\nВыходите...");
            }
            else if (currentFloor > needFloor)
            {
                DownwardMovement(currentFloor, needFloor, "\nВыходите...");
            }
            if (currentFloor == needFloor)
            {
                Console.WriteLine($"{needFloor} этаж...\nВыходите...");
            }
            currentFloor = needFloor;
        }

        private void UpwardMovement(int start, int end, string message) // Движение лифта вверх.
        {
            for (int i = start; i <= end; i++)
            {
                Console.WriteLine($"{i} этаж...");
                Thread.Sleep(300);
            }
            Console.WriteLine(message);
        }

        private void DownwardMovement(int start, int end, string message) // Движение лифта вниз.
        {
            for (int i = start; i >= end; i--)
            {
                Console.WriteLine($"{i} этаж...");
                Thread.Sleep(300);
            }
            Console.WriteLine(message);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Elevator elevator = new Elevator();
            bool ElevatorWard = true;
            
            while (ElevatorWard)
            {
                try
                {
                    Console.Write("На каком этаже вы находитесь: ");
                    int userFloor = Convert.ToInt32(Console.ReadLine());

                    if (userFloor <= 0 || userFloor > 20)
                    {
                        Console.WriteLine("Некоректные данные.");
                        break;
                    }

                    elevator.CheckFloor(userFloor);

                    Console.Write("\nНа какой этаж вам нужно: ");
                    int needFloor = Convert.ToInt32(Console.ReadLine());

                    if (needFloor <= 0 || needFloor > 20)
                    {
                        Console.WriteLine("Некоректные данные.");
                        break;
                    }

                    elevator.CheckFloor2(needFloor);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Некоректные данные.");
                    break;
                }
            }
        }
    }
}
