using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FightShip
{
    public partial class FightShip : Form
    {
        int ememyDx = -1;
        int projSpeed = 5;
        bool canFire = true;
        public FightShip()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Restart();
        }
        void Restart()
        {
            balls.Visible = false;
            boom.Visible = false;
            PirateShip.Visible = true;
            BallTimer.Enabled = false;
            TimerPirateShip.Enabled = true;
            canFire = true;
        }
        private void TimerShip_Tick(object sender, EventArgs e)
        {
            PirateShip.Location = new Point(PirateShip.Location.X + ememyDx, PirateShip.Location.Y);
            if (PirateShip.Location.X < 0 || PirateShip.Location.X > Width - PirateShip.Width - 10) { ememyDx = -ememyDx; }
        }

        private void TimerBall_Tick(object sender, EventArgs e)
        {
            balls.Location = new Point(balls.Location.X, balls.Location.Y - projSpeed);
            if (balls.Bounds.IntersectsWith(PirateShip.Bounds))
            {
                boom.Location = PirateShip.Location;
                PirateShip.Visible = false;
                balls.Visible = false;
                boom.Visible = true;
                BallTimer.Enabled=false;
                TimerPirateShip.Enabled=false;

                if (MessageBox.Show("Хотите сыграть еще раз?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Restart();
                }
                else
                {
                    this.Close();
                }
            }
            if (balls.Location.Y < 0)
            {
                canFire = true;
            }

        }

        private void ShipsGame_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && canFire == true)
            {
                balls.Location = new Point(Ship.Location.X + Ship.Width/2 - balls.Width / 2, Ship.Location.Y + Ship.Height / 2 - Ship.Height / 2);
                balls.Visible = true;
                BallTimer.Enabled = true;
                canFire = false;
            }
        }

        private void Ship_Click(object sender, EventArgs e)
        {

        }
    }
}
