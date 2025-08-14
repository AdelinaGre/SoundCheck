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

namespace SoundCheck.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

     


        private void BackToRegisterBtn_Click(object sender, EventArgs e)
        {
            Hide();
            RegisterForm form= new RegisterForm();
            form.ShowDialog();
            Close();

        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            this.LoginBtn = new RoundedButton();

            string email = UserBox.Text.Trim();
            string password = PassBox.Text;
            label6.Text = "";
            label4.Text = "";
            try
            {
               //in Firestore Database documentul e numit dupa email, de aceea cautam utilizatorii 
                var db = FirestoreHelper.database;
                DocumentReference docRef = db.Collection("UserData").Document(email);
                DocumentSnapshot snapshot = docRef.GetSnapshotAsync().Result; 
               
                if (snapshot.Exists)  //Aici eu verific daca in general exista un astfel de document
                {
                    // Convertesc documentul într-un obiect UserData
                    UserData data = snapshot.ConvertTo<UserData>();

                    bool isemailCorrect = email == data.Email; // aici verificam logica false
                    bool isPasswordCorrect = Security.Decrypt(data.Password, password); //true
                   
                    // In caz ca ambele is gresite
                    if (isemailCorrect && isPasswordCorrect)
                    {
                        MessageBox.Show("Login Success");
                        Hide();
                        MenuForm form = new MenuForm(data.Username);
                        form.ShowDialog();
                        Close();
                    }
                    // Verific email si daca e gresit afisez mesajul in label
                    else if (!isemailCorrect && isPasswordCorrect)
                    {
                        MessageBox.Show(data.Email);
                        label4.Text = "Email Incorrect";
                        label4.ForeColor = Color.Red;
                        label6.Text = ""; // Mentin golit mesajul de la parola
                    }
                    // Verificare doar parola
                    else if (isemailCorrect && !isPasswordCorrect)
                    {
                        label6.Text = "Password Incorrect";
                        label6.ForeColor = Color.Red;
                        label4.Text = ""; // Mentin golit mesajul de la parola
                    }
                    // Dacă ambele sunt greșite
                    else
                    {
                        MessageBox.Show("Login totally failed!");
                    }
                }
                else
                {
                  //  MessageBox.Show("Snapshot doesn't exist"); aici faceam debugging
                    label4.Text = "Email Incorrect";
                    label4.ForeColor = Color.Red;
                    label6.Text = ""; //  Mentin golit mesajul de la parola
                }
            }
            catch (Exception ex)
            {
                // In caz ca ambele is gresite si nu s-a putut realiza nici conectarea la Firebase
                MessageBox.Show("An error occurred: " + ex.Message);
                label4.Text = "Login totally Failed !";
                label4.ForeColor = Color.Red;
            }



        }
        //Am creat o metoda pentru a schimba starea butonului de4 show/hide password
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
