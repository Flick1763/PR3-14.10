using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PR3.бд;
namespace PR3
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void Back_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            Hide();
        }

        private void SaveData_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(nameTextBox.Text) || String.IsNullOrWhiteSpace(group_TextBox.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Не задан файл с фотографией!");
                return;
            }
            ModelEF model = new ModelEF();
            Student student = new Student();
            student.Name = nameTextBox.Text;
            student.Group_ = group_TextBox.Text;
            byte[] bImg = (byte[])new ImageConverter().ConvertTo(pictureBox1.Image, typeof(byte[]));    
            student.Photo = bImg;
            model.Student.Add(student);
            try
            {
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            MessageBox.Show("Сохранено");
            nameTextBox.Text = "";
            group_TextBox.Text = "";
            pictureBox1.Image = null;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Выюерите фото сотрудника";
            ofd.Filter = "Файлы JPG, PNG|*.jpg;*.png| Все файлы (*.*)|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
            }
        }
    }
}
