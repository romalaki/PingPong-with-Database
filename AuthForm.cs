using MySql.Data.MySqlClient;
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
    public partial class AuthForm : Form
    {
        public AuthForm()
        {
            InitializeComponent();
            textBox1.Text = "Введите логин";
            textBox2.Text = "Введите пароль";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "" || textBox1.Text == "Введите логин")
            {
                MessageBox.Show("Введите данные!");
                return;
            }
            if (textBox2.Text.Trim() == "" || textBox2.Text == "Введите пароль")
            {
                MessageBox.Show("Введите данные!");
                return;
            }

            DB db = new DB();
            MySqlCommand mySqlCommand = new MySqlCommand(
                "SELECT COUNT(id) FROM user WHERE login = @login AND password = @password;", db.GetConnection());
            mySqlCommand.Parameters.AddWithValue("login", textBox1.Text);
            mySqlCommand.Parameters.AddWithValue("password", Hash(textBox2.Text));

            db.OpenConn();
            int count = Convert.ToInt32(mySqlCommand.ExecuteScalar());
            if(count == 1)
            {
                //this.Hide();
                MessageBox.Show("Correct!");
                //MainForm mainForm = new MainForm();
                //mainForm.Show();
            }
            else MessageBox.Show("Неверный логин или пароль!");
            db.CloseConn();
        }

        private string Hash(string text)
        {
            byte[] data = Encoding.UTF8.GetBytes(text);
            using (var sha = new System.Security.Cryptography.SHA1Managed())
            {
                byte[] hash = sha.ComputeHash(data);
                return Convert.ToBase64String(hash);
            }
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (((TextBox)sender).Name == "textBox1" && textBox1.Text == "Введите логин")
            {
                textBox1.Text = "";
                textBox1.ForeColor = Color.White;
            }
            if (((TextBox)sender).Name == "textBox2" && textBox2.Text == "Введите пароль")
            {
                textBox2.Text = "";
                textBox2.UseSystemPasswordChar = true;
                textBox2.ForeColor = Color.White;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (((TextBox)sender).Name == "textBox1" && textBox1.Text.Trim() == "")
            {
                textBox1.Text = "Введите логин";
                textBox1.ForeColor = Color.LightGray;
            }
            if (((TextBox)sender).Name == "textBox2" && textBox2.Text.Trim() == "")
            {
                textBox2.Text = "Введите пароль";
                textBox2.UseSystemPasswordChar = false;
                textBox2.ForeColor = Color.LightGray;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Form1 mainForm = new Form1();
            mainForm.ShowDialog();
            this.Close();
        }
    }
}
