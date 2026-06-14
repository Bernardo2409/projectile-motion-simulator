using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Projeto_1
{
    public partial class MainForm : Form
    {
        private Timer _timer;
        private const int BallRadius = 10;
        private Point _ballPosition;
        private List<Point> _coordinates;

        public MainForm()
        {
            InitializeComponent();
            InitializeTimer();
        }


        private void InitializeTimer()
        {
            _timer = new Timer();
            _timer.Interval = 50; // change this to increase speed of drawing
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            try
            {
                var height = double.Parse(heightInput.Text); //  User Input
                var velocity = double.Parse(velocityInput.Text); // User Input
                var angle = double.Parse(angleInput.Text); // User Input

                double timeOfFlight;

                // Ball Box Dimensions: (1059, 412); 
                Ball.Movement(height, velocity, angle, out _coordinates, out var distance, out var maxY, out _, out _,
                    out timeOfFlight);
                Console.WriteLine(@"Distance: " + distance);

                maxY = _coordinates.Max(point => point.Y);
                Console.WriteLine("Max Y: " + maxY);

                // Set maximum allowed values
                var maxAllowedX = distance * 2  ; // 
                var maxAllowedY = maxY * 2  ; //
                //With these values, now they are set to scale and any input can be given!!!

                var scaleX = ballBox.Width / maxAllowedX;
                var scaleY = ballBox.Height / maxAllowedY;

                distanceLabel.Text = $@"Distance Achieved = {(int)distance}m";
                maxHeightLabel.Text = $@"Max Height Achieved = {(int)maxY}m";
                timeOfFlightLabel.Text = $@"Time of Flight = {timeOfFlight:0.00} Seconds";
             
                for (var i = 0; i < _coordinates.Count; i++)
                {
                    // Scale the coordinates to fit within the PictureBox
                    var scaledX = (int)(_coordinates[i].X * scaleX);
                    var scaledY = ballBox.Height - (int)(_coordinates[i].Y * scaleY); // Flip Y-axis (0 at the top)

                    _ballPosition.X = scaledX;
                    _ballPosition.Y = scaledY;

                    if (_coordinates[i].Y <= 0)
                    {
                        _timer.Stop();
                        Console.WriteLine(_coordinates[i]);
                        Console.WriteLine(@"Reached the ground!");
                        break; // Exit the loop when the ball reaches the ground
                    }

                    Console.WriteLine(_coordinates[i]);

                    // Update the ball position and trigger the refresh
                    ballBox.Invalidate(); // Forces the control to redraw
                    ballBox.Update();
                    ballBox.Refresh();

                    System.Threading.Thread.Sleep(50);
                }
            }
            catch (FormatException)
            {
                // Handle the case where input is not a valid number
                Console.WriteLine(@"Invalid input. Please enter valid numbers.");
            }
        }


        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                if (_ballPosition == null)
                    return;

                var x = _ballPosition.X - BallRadius;
                var y = _ballPosition.Y - BallRadius;
                var diameter = 2 * BallRadius;
                
                // Ensure the values are within valid ranges
                if (x < 0 || y < 0)
                    return;
                    
                // Draw the ball on the PictureBox
                using (Brush brush = new SolidBrush(Color.Black))
                {
                    e.Graphics.FillEllipse(brush, x, y, diameter, diameter);
                }
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"OverflowException: {ex.Message}");
            }
            
        }

        private void simulateButton_Click(object sender, EventArgs e)
        {
            _timer.Start();
        }

        private void ballBox_Click(object sender, EventArgs e)
        {

        }

        private void heightLabel_Click(object sender, EventArgs e)
        {

        }

        private void velocityLabel_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Visible = false;
            pictureBox2.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }

        private void panel2_Click(object sender, EventArgs e)
        {
           

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Credits user = new Credits();
            user.Show();
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }
    }
}