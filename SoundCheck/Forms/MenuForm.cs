using Google.Cloud.Firestore;
using SoundCheck.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace SoundCheck.Forms
{
    public partial class MenuForm : Form
    {
        private string _username;
        public MenuForm(string username)
        {
            InitializeComponent();
            _username = username;
            label2.Text = $"Hello, user  {_username} !";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Hide();
            TextFromSpeech form = new TextFromSpeech(_username);
            form.ShowDialog();
            Close();
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            Hide();
            SoundProgressBar form = new SoundProgressBar(_username);
            form.ShowDialog();
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Hide();
            SoundRecorderForm form = new SoundRecorderForm(_username);
            form.ShowDialog();
            Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Hide();
            LoginForm form = new LoginForm();
            form.ShowDialog();
            Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}
