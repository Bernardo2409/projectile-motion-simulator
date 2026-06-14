using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Projeto_1.Properties;

namespace Projeto_1
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.heightInput = new System.Windows.Forms.TextBox();
            this.velocityInput = new System.Windows.Forms.TextBox();
            this.angleInput = new System.Windows.Forms.TextBox();
            this.simulateButton = new System.Windows.Forms.Button();
            this.heightLabel = new System.Windows.Forms.Label();
            this.angleLabel = new System.Windows.Forms.Label();
            this.velocityLabel = new System.Windows.Forms.Label();
            this.fieldSizeLabel = new System.Windows.Forms.Label();
            this.distanceLabel = new System.Windows.Forms.Label();
            this.maxHeightLabel = new System.Windows.Forms.Label();
            this.timeOfFlightLabel = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.designBox = new System.Windows.Forms.PictureBox();
            this.ballBox = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.designBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ballBox)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // heightInput
            // 
            this.heightInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.heightInput.Location = new System.Drawing.Point(248, 461);
            this.heightInput.Name = "heightInput";
            this.heightInput.Size = new System.Drawing.Size(183, 29);
            this.heightInput.TabIndex = 2;
            // 
            // velocityInput
            // 
            this.velocityInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.velocityInput.Location = new System.Drawing.Point(248, 511);
            this.velocityInput.Name = "velocityInput";
            this.velocityInput.Size = new System.Drawing.Size(183, 29);
            this.velocityInput.TabIndex = 3;
            // 
            // angleInput
            // 
            this.angleInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.angleInput.Location = new System.Drawing.Point(248, 559);
            this.angleInput.Name = "angleInput";
            this.angleInput.Size = new System.Drawing.Size(183, 29);
            this.angleInput.TabIndex = 4;
            // 
            // simulateButton
            // 
            this.simulateButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simulateButton.Location = new System.Drawing.Point(833, 524);
            this.simulateButton.Name = "simulateButton";
            this.simulateButton.Size = new System.Drawing.Size(202, 67);
            this.simulateButton.TabIndex = 5;
            this.simulateButton.Text = "Simulate";
            this.simulateButton.UseVisualStyleBackColor = true;
            this.simulateButton.Click += new System.EventHandler(this.simulateButton_Click);
            // 
            // heightLabel
            // 
            this.heightLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.heightLabel.Location = new System.Drawing.Point(12, 464);
            this.heightLabel.Name = "heightLabel";
            this.heightLabel.Size = new System.Drawing.Size(211, 29);
            this.heightLabel.TabIndex = 7;
            this.heightLabel.Text = "Height: (in meters)";
            this.heightLabel.Click += new System.EventHandler(this.heightLabel_Click);
            // 
            // angleLabel
            // 
            this.angleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.angleLabel.Location = new System.Drawing.Point(12, 562);
            this.angleLabel.Name = "angleLabel";
            this.angleLabel.Size = new System.Drawing.Size(230, 29);
            this.angleLabel.TabIndex = 9;
            this.angleLabel.Text = "Angle (in degress)  ";
            // 
            // velocityLabel
            // 
            this.velocityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.velocityLabel.Location = new System.Drawing.Point(12, 514);
            this.velocityLabel.Name = "velocityLabel";
            this.velocityLabel.Size = new System.Drawing.Size(211, 29);
            this.velocityLabel.TabIndex = 10;
            this.velocityLabel.Text = "Velocity (in m/s)";
            this.velocityLabel.Click += new System.EventHandler(this.velocityLabel_Click);
            // 
            // fieldSizeLabel
            // 
            this.fieldSizeLabel.AutoSize = true;
            this.fieldSizeLabel.BackColor = System.Drawing.Color.LightSkyBlue;
            this.fieldSizeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fieldSizeLabel.Location = new System.Drawing.Point(460, 9);
            this.fieldSizeLabel.Name = "fieldSizeLabel";
            this.fieldSizeLabel.Size = new System.Drawing.Size(0, 25);
            this.fieldSizeLabel.TabIndex = 11;
            this.fieldSizeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // distanceLabel
            // 
            this.distanceLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.distanceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.distanceLabel.Location = new System.Drawing.Point(460, 461);
            this.distanceLabel.Name = "distanceLabel";
            this.distanceLabel.Size = new System.Drawing.Size(278, 30);
            this.distanceLabel.TabIndex = 12;
            // 
            // maxHeightLabel
            // 
            this.maxHeightLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.maxHeightLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maxHeightLabel.Location = new System.Drawing.Point(460, 511);
            this.maxHeightLabel.Name = "maxHeightLabel";
            this.maxHeightLabel.Size = new System.Drawing.Size(278, 30);
            this.maxHeightLabel.TabIndex = 13;
            // 
            // timeOfFlightLabel
            // 
            this.timeOfFlightLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.timeOfFlightLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.timeOfFlightLabel.Location = new System.Drawing.Point(460, 559);
            this.timeOfFlightLabel.Name = "timeOfFlightLabel";
            this.timeOfFlightLabel.Size = new System.Drawing.Size(278, 30);
            this.timeOfFlightLabel.TabIndex = 14;
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.Desktop;
            this.button1.Location = new System.Drawing.Point(427, 175);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(231, 115);
            this.button1.TabIndex = 17;
            this.button1.Text = "START";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox2.Image = global::Projeto_1.Properties.Resources.OwRu2;
            this.pictureBox2.InitialImage = global::Projeto_1.Properties.Resources.transferir;
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(1062, 620);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 16;
            this.pictureBox2.TabStop = false;
            // 
            // designBox
            // 
            this.designBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.designBox.BackColor = System.Drawing.Color.OliveDrab;
            this.designBox.Location = new System.Drawing.Point(0, 408);
            this.designBox.Name = "designBox";
            this.designBox.Size = new System.Drawing.Size(1062, 47);
            this.designBox.TabIndex = 1;
            this.designBox.TabStop = false;
            // 
            // ballBox
            // 
            this.ballBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ballBox.BackColor = System.Drawing.Color.LightSkyBlue;
            this.ballBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ballBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ballBox.Location = new System.Drawing.Point(0, 0);
            this.ballBox.Margin = new System.Windows.Forms.Padding(0);
            this.ballBox.Name = "ballBox";
            this.ballBox.Size = new System.Drawing.Size(1059, 412);
            this.ballBox.TabIndex = 0;
            this.ballBox.TabStop = false;
            this.ballBox.Click += new System.EventHandler(this.ballBox_Click);
            this.ballBox.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkSlateGray;
            this.panel1.Controls.Add(this.button2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1062, 34);
            this.panel1.TabIndex = 19;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.DarkSlateGray;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button2.Location = new System.Drawing.Point(466, -16);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(137, 64);
            this.button2.TabIndex = 0;
            this.button2.Text = "Credits";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1062, 619);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.timeOfFlightLabel);
            this.Controls.Add(this.maxHeightLabel);
            this.Controls.Add(this.distanceLabel);
            this.Controls.Add(this.fieldSizeLabel);
            this.Controls.Add(this.velocityLabel);
            this.Controls.Add(this.angleLabel);
            this.Controls.Add(this.heightLabel);
            this.Controls.Add(this.simulateButton);
            this.Controls.Add(this.angleInput);
            this.Controls.Add(this.velocityInput);
            this.Controls.Add(this.heightInput);
            this.Controls.Add(this.designBox);
            this.Controls.Add(this.ballBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.Text = "Projectile Motion";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.designBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ballBox)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label timeOfFlightLabel;

        private System.Windows.Forms.Label maxHeightLabel;

        private System.Windows.Forms.Label distanceLabel;

        private System.Windows.Forms.Label fieldSizeLabel;

        private System.Windows.Forms.Label velocityLabel;

        private System.Windows.Forms.Label angleLabel;

        private System.Windows.Forms.Label heightLabel;

        private System.Windows.Forms.Button simulateButton;

        

        private System.Windows.Forms.TextBox angleInput;

        private System.Windows.Forms.TextBox velocityInput;

        private System.Windows.Forms.TextBox heightInput;

        private System.Windows.Forms.PictureBox ballBox;

        private System.Windows.Forms.PictureBox designBox;

        #endregion
        private PictureBox pictureBox2;
        private Button button1;
        private Panel panel1;
        private Button button2;
    }
}