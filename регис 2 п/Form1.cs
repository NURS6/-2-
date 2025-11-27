using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; 
using System.IO;
using System.Security.Cryptography.X509Certificates;

namespace регис_2_п
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // 
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

       
        private bool IsUserExists(string username)
        {
            // 1. Эгер файл жок болсо, анда эч ким катталган эмес деген сөз.
            if (!File.Exists(username))
            {
                return false;
            }

            try
            {
                // 2. Файлдагы бардык саптарды окуйбуз.
                string[] lines = File.ReadAllLines(username);

                // 3. Ар бир сапты текшеребиз.
                foreach (string line in lines)
                {
                    // Сап бош эмес болсо
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        // 'логин|пароль' форматында болгондуктан, '|' аркылуу бөлүп алабыз.
                        string[] parts = line.Split('|');

                        // Эгерде бизде логин бар болсо (parts[0])
                        if (parts.Length > 0)
                        {
                            // Атын салыштырабыз, регистрди эске албайбыз (мисалы, "Ali" менен "ali" бирдей).
                            if (parts[0].Trim().Equals(username.Trim(), StringComparison.OrdinalIgnoreCase))
                            {
                                return true; // Колдонуучу табылды!
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Файл менен иштөөдө ката кетсе (мисалы, файл кулпуланып калса)
                MessageBox.Show($"Файл менен иштөөдө ката кетти: {ex.Message}");
            }

            return false; // Колдонуучу табылган жок.
        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Текстовые поляңыздардын аттарын колдонуңуз: txtUsername, txtPassword, txtConfirmPassword, lblMessage
            string username = txtUsername.Text.Trim(); // Атын алабыз жана боштуктарды алып салабыз
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // 1. Бош талааларды текшерүү (Проверка заполнения)
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                lblMessage.Text = "Сураныч, бардык талааларды толтуруңуз.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // 2. Паролдордун дал келишин текшерүү (Проверка совпадения паролей)
            if (password != confirmPassword)
            {
                lblMessage.Text = "Паролдор дал келбей жатат!";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // 3. Колдонуучунун бар-жогун текшерүү (Проверка на существующего пользователя)
            if (IsUserExists(username))
            {
                lblMessage.Text = "Мындай ат менен колдонуучу буга чейин катталган.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // 4. Ийгиликтүү Каттоо жана Сактоо (Сохранение)

            // Сактоо форматы: "логин|пароль"
            string userData = $"{username}|{password}";

            try
            {
                // Маалыматты файлдын аягына кошуу. Environment.NewLine - бул кийинки сапка өтүү.
                File.AppendAllText(username, userData + Environment.NewLine);

                lblMessage.Text = "Ийгиликтүү катталды!";
                lblMessage.ForeColor = System.Drawing.Color.Green;

                // Талааларды тазалоо
                txtUsername.Clear();
                txtPassword.Clear();
                txtConfirmPassword.Clear();
            }
            catch (Exception ex)
            {
                // Сактоодо ката кетсе
                lblMessage.Text = $"Маалыматты сактоодо ката кетти: {ex.Message}";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
