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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            textBox1.Text = "Введите почту";
            textBox2.Text = "Введите логин";
            textBox3.Text = "Введите пароль";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "" || textBox1.Text == "Введите почту")
            {
                MessageBox.Show("Введите данные!");
                return;
            }
            if (textBox2.Text.Trim() == "" || textBox2.Text == "Введите логин")
            {
                MessageBox.Show("Введите данные!");
                return;
            }
            if (textBox3.Text.Trim() == "" || textBox3.Text == "Введите пароль")
            {
                MessageBox.Show("Введите данные!");
                return;
            }

            DB db = new DB();
            MySqlCommand mySqlCommand = new MySqlCommand(
                "INSERT INTO user (email,login,password) VALUES (@email, @login, @password);", db.GetConnection());
            mySqlCommand.Parameters.AddWithValue("email", textBox1.Text);
            mySqlCommand.Parameters.AddWithValue("login", textBox2.Text);
            mySqlCommand.Parameters.AddWithValue("password", Hash(textBox3.Text));

            db.OpenConn();


            try
            {
                if (mySqlCommand.ExecuteNonQuery() == 1) MessageBox.Show("Аккаунт создан!");
                else MessageBox.Show("Ошибка!");
            }catch (MySqlException ex) { 
                if(ex.Number == 1062) MessageBox.Show("Такой логин уже существует!");
                else MessageBox.Show("Ошибка подключения к базе данных! " + ex.Message);
            }
            db.CloseConn();
        }

        private string Hash(string text) { 
            byte[] data = Encoding.UTF8.GetBytes(text);
            using(var sha = new System.Security.Cryptography.SHA1Managed())
            {
                byte[] hash = sha.ComputeHash(data);
                return Convert.ToBase64String(hash);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            AuthForm mainForm = new AuthForm();
            mainForm.ShowDialog();
            this.Close();
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (((TextBox)sender).Name == "textBox1" && textBox1.Text == "Введите почту") {
                textBox1.Text = "";
                textBox1.ForeColor = Color.White;
            }
            if (((TextBox)sender).Name == "textBox2" && textBox2.Text == "Введите логин")
            {
                textBox2.Text = "";
                textBox2.ForeColor = Color.White;
            }
            if (((TextBox)sender).Name == "textBox3" && textBox3.Text == "Введите пароль")
            {
                textBox3.Text = "";
                textBox3.UseSystemPasswordChar = true;
                textBox3.ForeColor = Color.White;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (((TextBox)sender).Name == "textBox1" && textBox1.Text.Trim() == "")
            {
                textBox1.Text = "Введите почту";
                textBox1.ForeColor = Color.LightGray;
            }
            if (((TextBox)sender).Name == "textBox2" && textBox2.Text.Trim() == "")
            {
                textBox2.Text = "Введите логин";
                textBox2.ForeColor = Color.LightGray;
            }
            if (((TextBox)sender).Name == "textBox3" && textBox3.Text.Trim() == "")
            {
                textBox3.Text = "Введите пароль";
                textBox3.ForeColor = Color.LightGray;
                textBox3.UseSystemPasswordChar = false;
            }
        }
    }
}
