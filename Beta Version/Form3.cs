using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace Beta_Version
{
    public partial class Receipt : Form
    {
        private List<string> checkedDescriptions = new List<string>();

        Bitmap memoryImage;
        public Receipt()
        {
            InitializeComponent();
            button2.Visible = false;
            button4.Visible = false;
        }
        
        public void SetData(string result, string payment)
        {
            label8.Text = "DATE OF PURCHASE:" + DateTime.Now.ToShortDateString();
            label1.Text = "TOTAL AMOUNT TO PAY:₱" + result;
            label2.Text = "PAYMENT METHOD:" + payment;
            
        }
        public DateTime TodayDate { get; private set; }
        public void SetData(string result, string payment, List<string> descriptions)
        {
            SetData(result, payment);
            this.checkedDescriptions = descriptions;
            listBox1.Items.AddRange(checkedDescriptions.ToArray());
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            // area to be printed
            Rectangle printArea = new Rectangle(0, 0, 800, 600); // Adjust the height value (600) as needed

            // Print the specified area of the bitmap
            e.Graphics.DrawImage(bitmap, printArea, printArea, GraphicsUnit.Pixel);
        }

        Bitmap bitmap;

        private void button4_Click(object sender, EventArgs e)
        {
            // Get the entire form's size, including non-client areas
            Rectangle bounds = this.Bounds;
            Size formSize = new Size(bounds.Width, bounds.Height);

            // Create a bitmap large enough to hold the entire form
            bitmap = new Bitmap(formSize.Width, formSize.Height);

            // Draw the form into the bitmap
            this.DrawToBitmap(bitmap, new Rectangle(0, 0, formSize.Width, formSize.Height));

            // Show the print preview dialog
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Show a message box
            DialogResult result = MessageBox.Show("THANK YOU FOR SHOPPING", "DONE", MessageBoxButtons.OK);

            if (result == DialogResult.OK)
            {
                // Close the current instance of Form3
                this.Close();

                // Open a new instance of Form1
                Form1 newForm1 = new Form1();
                newForm1.Show();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 form1 = Application.OpenForms.OfType<Form1>().FirstOrDefault();
            if (form1 != null)
            {
                this.Hide();
                form1.BringToFront();
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string inputText = textBox2.Text.Trim(); // Get the input text and remove leading/trailing whitespace
            string name = textBox1.Text;
            double num;
            if (double.TryParse(inputText, out num))
            {
                // Check if the input contains only digits and is between 11 and 12 digits long
                Regex regex = new Regex(@"^\d{11,12}$");
                if (regex.IsMatch(inputText))
                {
                    // Input is a valid Philippine contact number (11 or 12 digits)
                    button2.Visible = true;
                    button4.Visible = true;
                }
                else
                {
                    // Input contains letters, special characters, or is not between 11 and 12 digits long
                    if (inputText.Length < 11)
                    {
                        MessageBox.Show("Error: Please enter a number with at least 11 digits for a Philippine contact number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Error: Please enter a number with no more than 12 digits for a Philippine contact number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                // Input is not a valid number
                MessageBox.Show("Error: Please enter a valid number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
