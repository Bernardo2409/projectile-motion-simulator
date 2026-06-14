using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Projeto_1
{
    public class Ball
    {
        public static void Movement(double height, double velocity, double angles, out List<Point> coordinates,
            out double distance, out double maxY, out double velocityX, out double velocityY, out double timeOfFlight)
        {
            // Assuming that position of Ball starts at (0,0)
            distance = 0;
            double time = 0; // Start at one second, because in t0, the ball is still in the origin point.
            const double gravity = 9.8;
            var ballInTheAir = true;
            var anglesConverted = angles * Math.PI / 180;
            velocityX = velocity * Math.Cos(anglesConverted); // Velocity of X is constant, due to vacuum
            velocityY = velocity * Math.Sin(anglesConverted);
            timeOfFlight = ((2 * velocity * Math.Sin(anglesConverted)) / gravity) + (2 * height / gravity);
            Console.WriteLine("Initial Velocity of X: " + velocityX);
            Console.WriteLine("Initial Velocity of Y: " + velocityY);

            coordinates = new List<Point>();
            double posY = height; // Initialize posY with the initial height

            while (ballInTheAir)
            {
                var posX = velocity * time * Math.Cos(anglesConverted);
                posY = height + velocityY * time - 0.5 * gravity * Math.Pow(time, 2);

                if (posY >= 0)
                {
                    coordinates.Add(new Point(x: (int)posX, y: (int)posY));
                    time += 0.5; // increment each half a second
                    if (time == 1)
                    {
                        Console.WriteLine($@"Coordinate at 1 Second: ({posX},{posY})");
                    }
                }
                else
                {
                    //Creation of the last Point
                    posY = 0; // Calculate PosX when y reaches the ground
                    posX = velocity * timeOfFlight * Math.Cos(anglesConverted);
                    Console.WriteLine($@"Coordinates last point: {posX},{posY}");
                    coordinates.Add(new Point(x: (int)posX, y: (int)posY)); // this is the last point
                    Console.WriteLine($@"A total of:{timeOfFlight} seconds");
                    ballInTheAir = false;
                }
            }

            maxY = coordinates.Max(point => point.Y);
            distance = coordinates.Max(point => point.X);
        }
    }
}