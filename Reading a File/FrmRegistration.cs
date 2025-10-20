using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reading_a_File
{
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();
        }

        private void SetPlaceholder(TextBox textBox, string placeholder)
        {
            textBox.Text = placeholder;
            textBox.ForeColor = Color.Gray;

            textBox.Enter += (s, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }

        private void FrmRegistration_Load(object sender, EventArgs e)
        {
            SetPlaceholder(stdNo, "Enter Student Number");
            SetPlaceholder(Fname, "Enter First Name");
            SetPlaceholder(Lname, "Enter Last Name");
            SetPlaceholder(Mname, "Enter Middle Name");
            SetPlaceholder(Cnum, "Enter Contact Number");
            SetPlaceholder(Age, "Enter Age");

            // Program ComboBox
            comboBoxProgram.Items.Insert(0, "-- Select Program --");
            comboBoxProgram.SelectedIndex = 0;
            comboBoxProgram.DrawMode = DrawMode.OwnerDrawFixed;
            comboBoxProgram.DrawItem += comboBox_DrawItem;

            // Gender ComboBox
            comboBoxGender.Items.Insert(0, "-- Select Gender --");
            comboBoxGender.SelectedIndex = 0;
            comboBoxGender.DrawMode = DrawMode.OwnerDrawFixed;
            comboBoxGender.DrawItem += comboBox_DrawItem;
        }

        private void comboBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            ComboBox cb = sender as ComboBox;
            string text = cb.Items[e.Index].ToString();
            bool isPlaceholder = (e.Index == 0 && text.StartsWith("--"));

            e.DrawBackground();

            using (Brush brush = new SolidBrush(isPlaceholder ? Color.Gray : Color.Black))
            {
                e.Graphics.DrawString(text, cb.Font, brush, e.Bounds);
            }

            e.DrawFocusRectangle();
        }

        public static string setFileName;
        private void button1_Click_1(object sender, EventArgs e)
        {
            if (comboBoxProgram.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a valid Program.");
                return;
            }

            if (comboBoxGender.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a valid Gender.");
                return;
            }


            string std = (stdNo.ForeColor == Color.Gray) ? "" : stdNo.Text;
            string fname = (Fname.ForeColor == Color.Gray) ? "" : Fname.Text;
            string lname = (Lname.ForeColor == Color.Gray) ? "" : Lname.Text;
            string mname = (Mname.ForeColor == Color.Gray) ? "" : Mname.Text;
            string prgrm = comboBoxProgram.Text;
            string ctctno = (Cnum.ForeColor == Color.Gray) ? "" : Cnum.Text;
            string age = (Age.ForeColor == Color.Gray) ? "" : Age.Text;
            string gender = comboBoxGender.Text;
            string bday = dateTimePicker1.Text;


            if (string.IsNullOrWhiteSpace(std))
            {
                MessageBox.Show("Student Number is required.");
                return;
            }

            string setFileName = std + ".txt";  
            string folderPath = Path.Combine(Application.StartupPath, "Data");         
            Directory.CreateDirectory(folderPath);
            string fullPath = Path.Combine(folderPath, setFileName);


            try
            {
                using (StreamWriter outputFile = new StreamWriter(fullPath))
                {
                    outputFile.WriteLine("Student No: " + std);
                    outputFile.WriteLine();
                    outputFile.WriteLine("First Name: " + fname);
                    outputFile.WriteLine();
                    outputFile.WriteLine("Last Name: " + lname);
                    outputFile.WriteLine();
                    outputFile.WriteLine("Middle Name: " + mname);
                    outputFile.WriteLine();
                    outputFile.WriteLine("Program: " + prgrm);
                    outputFile.WriteLine();
                    outputFile.WriteLine("Contact Number: " + ctctno);
                    outputFile.WriteLine();
                    outputFile.WriteLine("Age: " + age);
                    outputFile.WriteLine();
                    outputFile.WriteLine("Gender: " + gender);
                    outputFile.WriteLine();
                    outputFile.WriteLine("Birthday: " + bday);
                }

                MessageBox.Show($"Registration saved to {fullPath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving");


            }
        }
    }
}


