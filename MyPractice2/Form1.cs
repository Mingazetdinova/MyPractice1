using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyPractice2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonAdmin_Click(object sender, EventArgs e)
        {
            if (textBoxParol.Text == "admin123")
            {
                // Пароль верный - открываем вторую форму (панель администратора)
                Form2 adminForm = new Form2();
                adminForm.Show(); // Показываем админку
                this.Hide();      // Скрываем текущую форму входа
            }
            else
            {
                // Пароль неверный - показываем сообщение об ошибке
                MessageBox.Show("Неверный пароль администратора!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Очищаем поле, чтобы можно было попробовать снова
                textBoxParol.Clear();
            }
        }

        private void buttonUser_Click(object sender, EventArgs e)
        {
            Form3 reviewForm = new Form3();
            reviewForm.Show();
            this.Hide();
        }
    }
}
