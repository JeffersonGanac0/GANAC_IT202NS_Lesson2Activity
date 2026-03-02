using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;




namespace GANAC_IT202NS_Lesson2Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // --- CORE FUNCTIONALITY ---

        private void Form1_Load(object sender, EventArgs e)
        {

            dataGridView1.ColumnCount = 6;
            dataGridView1.Columns[0].Name = "Course Code";
            dataGridView1.Columns[1].Name = "Description";
            dataGridView1.Columns[2].Name = "Unit/Lab";
            dataGridView1.Columns[3].Name = "Credit Units";
            dataGridView1.Columns[4].Name = "Time";
            dataGridView1.Columns[5].Name = "Day";


            // Question 3: Populate ComboBox
            Programs_ComboBox.Items.Add("BS Civil Engineering");
            Programs_ComboBox.Items.Add("BS Electrical Engineering");
            Programs_ComboBox.Items.Add("BS Computer Engineering");
        }

        private void Browse_Button_Click(object sender, EventArgs e)
        {
            // Question 2: Browse button
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.png;*.jpeg";
            if (open.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = new Bitmap(open.FileName);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void NewCancel_Button_Click(object sender, EventArgs e)
        {
            // Question 4: Clear all inputs
            foreach (Control c in this.Controls)
            {
                if (c is TextBox) ((TextBox)c).Clear();
            }
            dataGridView1.Rows.Clear();
            pictureBox1.Image = null;
        }

        private void Submit_Button_Click(object sender, EventArgs e)
        {
            // Question 5: Submit data to grid
            dataGridView1.Rows.Add(
                CourseCode_TextBox.Text,
                CourseDesc_TextBox.Text,
                UnitLaboratory_TextBox.Text,
                CreditUnits_TextBox.Text,
                Time_TextBox.Text,
                Day_TextBox.Text
            );
        }

        // --- DUMMY METHODS (Required by Designer to stop the "Blank UI" error) ---

        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void DateEnrolled_DateTimePicker_ValueChanged(object sender, EventArgs e) { }
        private void textBox13_TextChanged(object sender, EventArgs e) { }
        private void textBox15_TextChanged(object sender, EventArgs e) { }
        private void label12_Click(object sender, EventArgs e) { }
        private void label15_Click(object sender, EventArgs e) { }
        private void textBox16_TextChanged(object sender, EventArgs e) { }
        private void label22_Click(object sender, EventArgs e) { }
        private void label27_Click(object sender, EventArgs e) { }
    }
}