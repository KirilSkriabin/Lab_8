using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_8
{
    public partial class Form1 : Form
    {
        private Timer timer = new Timer();

        private Color[] colors = new Color[]
        {
            Color.White,
            Color.Red,
            Color.Orange,
            Color.DodgerBlue,
            Color.MediumPurple,
            Color.LimeGreen
        };

        private int currentIndex = 0;
        private float progress = 0f;

        public Form1()
        {
            InitializeComponent();

            timer.Interval = 30;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            progress += 30f / 5000f; // 5 секунд на перехід

            if (progress >= 1f)
            {
                progress = 0f;
                currentIndex = (currentIndex + 1) % (colors.Length - 1);
            }

            Color from = colors[currentIndex];
            Color to = colors[currentIndex + 1];

            this.BackColor = Color.FromArgb(
                (int)(from.R + (to.R - from.R) * progress),
                (int)(from.G + (to.G - from.G) * progress),
                (int)(from.B + (to.B - from.B) * progress)
            );
        }
    }
}