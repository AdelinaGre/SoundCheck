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
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Google.Type;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace SoundCheck.Forms
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void BackToLoginBtn_Click(object sender, EventArgs e)
        {
            Hide();
            LoginForm form = new LoginForm();
            form.ShowDialog();
            Close();
        }
        //aici am facut validarea emailului
        private void RegBtn_Click(object sender, EventArgs e)
        {
            if (!IsValidEmail(EmailBox.Text.Trim()))
            {
                MessageBox.Show("Invalid email format.");
                return;
            }

            var db = FirestoreHelper.database;
            if (CheckIfUserAlreadyExist(EmailBox.Text.Trim())) //in caz ca deja avem un user logat cu acelasi email
            {
                MessageBox.Show("User Already Exist");
                return;
            }
            var data = GetWriteData();
            string email = EmailBox.Text.Trim();  // Din motiv ca in orice aplicate ne putem inregistra cu un singur email, am decis sa il folosesc ca id document
            DocumentReference docRef = db.Collection("UserData").Document(email); // Folosim email-ul ca ID
            docRef.SetAsync(data);  // Salvăm datele utilizatorului
            MessageBox.Show("Successfully registered");
        }

        private UserData GetWriteData() //introduc valorile in baza de dsate
        {
            string username = UserBox.Text.Trim();
            string password = Security.Encrypt(PassBox.Text);
            string email = EmailBox.Text.Trim();

            return new UserData()
            {
                Username = username,
                Email = email,
                Password = password
            };
        }

        private bool CheckIfUserAlreadyExist(string email)
        {
           
            var db = FirestoreHelper.database;
            var query = db.Collection("UserData").WhereEqualTo("Email", email).Limit(1); // Căutăm după email
            var snapshot = query.GetSnapshotAsync().Result;

            return snapshot.Documents.Count > 0;
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var emailRegex = new Regex("^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$", RegexOptions.Compiled);

                return emailRegex.IsMatch(email);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void ShowPasswordBtn_Click(object sender, EventArgs e)
        {
            if (PassBox.UseSystemPasswordChar)
            {
                
                PassBox.UseSystemPasswordChar = false;
                ShowPasswordBtn.Text = "Hide Password";
            }
            else
            {
             
                PassBox.UseSystemPasswordChar = true;
                ShowPasswordBtn.Text = "Show Password";
            }
        }
    }
}
