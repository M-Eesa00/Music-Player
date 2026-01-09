using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Media_Player
{
    public partial class Form1 : Form
    {
            string[] paths, files;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = true;
            ofd.Filter = "Music Files|*.mp3;*.wav";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                listBox1.Items.Clear();
                files = ofd.SafeFileNames; // Display names
                paths = ofd.FileNames;     // Full paths

                for (int i = 0; i < files.Length; i++)
                {
                    listBox1.Items.Add(files[i]);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //axWindowsMediaPlayer1.Ctlcontrols.play();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.Ctlcontrols.pause();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.Ctlcontrols.stop();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1) // Ensure something is actually selected
            {
                // Use the 'paths' array which contains the FULL location of the file
                axWindowsMediaPlayer1.URL = paths[listBox1.SelectedIndex];

                // Explicitly tell it to play
                axWindowsMediaPlayer1.Ctlcontrols.play();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                // Update the slider to match the music
                
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
