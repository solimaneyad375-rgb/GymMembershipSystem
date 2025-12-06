using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GymMembershipSystem
{
    public partial class PaymentsForm : Form
    {
        string fileName = "Payments.txt";
        public PaymentsForm()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void PaymentsForm_Load(object sender, EventArgs e)
        {
            if (!File.Exists(fileName))
            {
                FileStream fs = new FileStream(fileName, FileMode.Create);
                fs.Close();
            }
        }

        private void AddPayment_Click(object sender, EventArgs e)
        {
            string name = MemberName.Text;
            string amount = Amount.Text;
            string date = Date.Text;

            if (name == "" || amount == "" || date == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            FileStream fs = new FileStream(fileName, FileMode.Append);
            StreamWriter sw = new StreamWriter(fs);

            sw.WriteLine(name + "#" + amount + "#" + date);

            sw.Close();
            fs.Close();

            MessageBox.Show("Payment Added Successfully!");

            MemberName.Clear();
            Amount.Clear();
            Date.Clear();
        }

        private void DisplayPayments_Click(object sender, EventArgs e)
        {
            FileStream fs = new FileStream(fileName, FileMode.Open);
            StreamReader sr = new StreamReader(fs);

            string line;
            string data = "";

            while ((line = sr.ReadLine()) != null)
            {
                string[] arr = line.Split('#');
                data += "Name: " + arr[0] +
                        " | Amount: " + arr[1] +
                        " | Date: " + arr[2] + "\n";
            }

            sr.Close();
            fs.Close();

            if (data == "")
                MessageBox.Show("No Payments Found");
            else
                MessageBox.Show(data);
        }

        private void SearchPayment_Click(object sender, EventArgs e)
        {
            string key = MemberName.Text;

            if (key == "")
            {
                MessageBox.Show("Enter member name to search");
                return;
            }

            FileStream fs = new FileStream(fileName, FileMode.Open);
            StreamReader sr = new StreamReader(fs);

            string line;
            bool found = false;

            while ((line = sr.ReadLine()) != null)
            {
                string[] arr = line.Split('#');

                if (arr[0] == key)
                {
                    found = true;
                    MessageBox.Show(
                        "Name: " + arr[0] +
                        "\nAmount: " + arr[1] +
                        "\nDate: " + arr[2]
                    );
                    break;
                }
            }

            sr.Close();
            fs.Close();

            if (!found)
                MessageBox.Show("Payment Not Found");
        }

        private void DeletePayment_Click(object sender, EventArgs e)
        {
            string key = MemberName.Text;

            if (key == "")
            {
                MessageBox.Show("Enter member name to delete payment");
                return;
            }

            FileStream fs1 = new FileStream(fileName, FileMode.Open);
            StreamReader sr = new StreamReader(fs1);

            FileStream fs2 = new FileStream("tempPay.txt", FileMode.Create);
            StreamWriter sw = new StreamWriter(fs2);

            string line;
            bool deleted = false;

            while ((line = sr.ReadLine()) != null)
            {
                string[] arr = line.Split('#');

                if (arr[0] == key)
                {
                    deleted = true;
                    continue; 
                }

                sw.WriteLine(line);
            }

            sr.Close();
            fs1.Close();
            sw.Close();
            fs2.Close();

            File.Delete(fileName);
            File.Move("tempPay.txt", fileName);

            if (deleted)
                MessageBox.Show("Payment Deleted Successfully!");
            else
                MessageBox.Show("Payment Not Found");
        }
    }
}
