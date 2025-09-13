using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace itproger
{
    public partial class PinPong : Form
    {
        private int speed_Ver = 5;
        private int speed_Hor = 5;
        private int speed_platform = 15;

        private int score = 0;

        public PinPong()
        {
            InitializeComponent();
            platform.Focus();
        }

        private void PinPong_Load(object sender, EventArgs e)
        {

        }

        private void platform_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
        }

        private void PinPong_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.A || e.KeyCode == Keys.Left) && platform.Left >0)
            {
                platform.Left -= speed_platform;
            }
            else if ((e.KeyCode == Keys.D || e.KeyCode == Keys.Right) && platform.Right <= this.ClientSize.Width)
            {
                platform.Left += speed_platform;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            ball.Left += speed_Hor;
            ball.Top += speed_Ver; 
            if (ball.Left <= 0 || ball.Right >= this.ClientSize.Width) speed_Hor = -speed_Hor;
            if (ball.Top <= 0) speed_Ver = -speed_Ver;
            if (ball.Bottom >= this.ClientSize.Height)
            {
                timer1.Stop();
                MessageBox.Show("Game Over! Your score: " + score.ToString());
                score = 0;
                label1.Text = score.ToString();
                ball.Location = new Point(12, 12);
                speed_Hor = 5;
                speed_Ver = 5;
                timer1.Start();
            }
            if (ball.Bounds.IntersectsWith(platform.Bounds))
            {
                speed_Ver = -speed_Ver;
                score++;
                label1.Text = score.ToString();
            }

        }
    }
}
