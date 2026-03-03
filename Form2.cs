using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace PingPong_game
{
    public partial class Form2 : Form
    {
        
        int ballx = 5;
        int bally = 5;
        int speed = 2;
        Random rand = new Random();
        int computer_speedChange = 50;
        int player1_score = 0;
        int Computer_score = 0;
        int player_Speed = 8;
        bool goUp , goDown ;

        int[] i = { 5, 6, 8, 9 };
        int[] j = { 10, 9, 8, 11, 12 };

        public Form2()
        {
            InitializeComponent();
        }

        private void gametimerEvent(object sender, EventArgs e)
        {
            ball.Top -= bally;
            ball.Left -= ballx;
            this.Text = "PlayerScore" + player1_score + "--COmputer Score : " + Computer_score;

            if (ball.Top < 0 || ball.Bottom > this.ClientSize.Height)

                    { bally = speed;  }
            if (ball.Left < 2)
            { ball.Left = 300;
                ballx = -bally;
                Computer_score++;
            }
            if (ball.Right > this.ClientSize.Width)
            { ball.Left = 300;
                ballx = -ballx; 
                player1_score++;
            }
            if (Computer.Top <= 1)
            { Computer.Top = 0; }
            else if (Computer.Bottom >= this.ClientSize.Height)
            { Computer.Top = this.ClientSize.Height - Computer.Height;
            }
            if (ball.Top < Computer.Top + (Computer.Height / 2) && ball.Left > 300)
            { Computer.Top -= speed; }
            if (ball.Top > Computer.Top + (Computer.Height / 2) && ball.Left > 300)
            { Computer.Top += speed; }
            computer_speedChange -= 1;
            if (computer_speedChange > 0)
            { speed = i[rand.Next(i.Length)]; }
            computer_speedChange = 50;
            if (goDown && Player.Top + Player.Height < this.ClientSize.Height)
            { Player.Top += player_Speed; }
            if (goUp && Player.Top + Player.Height < this.ClientSize.Height)
            { Player.Top -= player_Speed; }
            CheckCollision(ball, Player, Player.Right + 5);
            CheckCollision(ball, Computer, Computer.Left  - 35);
            if (Computer_score > 5)
            { GameOver("You lost this game"); }
            else if (player1_score > 5)
            { GameOver("you won this game"); }



        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if  (e.KeyCode == Keys.Down)
                    { goDown = true;  }
            if (e.KeyCode == Keys.Up)
            { goUp = true;  }
        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            { goDown = false;  }
            if (e.KeyCode == Keys.Up)
            { goUp = false; }
        }
        private void CheckCollision(PictureBox PicOne, PictureBox PicTwo, int offset)
        {
            if (PicOne.Bounds.IntersectsWith(PicTwo.Bounds))
            { PicOne.Left = offset;
                int x = j[rand.Next(j.Length)];
                int y = i[rand.Next(i.Length)];
                if (ballx < 0)
                { ballx = x; }
                else { ballx = -x; }
                if (bally < 0)
                { bally = y; }
                else { bally = -y; }
            }
        }
        private void GameOver(string winner)
        {
            gameTimer.Stop();
            MessageBox.Show("Game Over! " + winner + " wins!");
            Application.Exit();
        }
    }
}
