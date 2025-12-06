using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GymMembershipSystem
{
    public partial class MembersForm : Form
    {
        string fileName = "Members.txt";
        public MembersForm()
        {
            InitializeComponent();
            if (!File.Exists(fileName))
                File.Create(fileName).Close();
        }
        

        private void MembersForm_Load(object sender, EventArgs e)
        {
            if (!File.Exists(fileName))
            {
                FileStream fs = new FileStream(fileName, FileMode.Create);
                fs.Close();
            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            {
                string name = MemberName.Text;
                string age = MemberAge.Text;
                string phone = MemberPhone.Text;
                string type = MembershipType.Text;

                if (name == "" || age == "" || phone == "" || type == "")
                {
                    MessageBox.Show("Please fill all fields");
                    return;
                }
                FileStream fs = new FileStream(fileName, FileMode.Append, FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs);
                

                sw.WriteLine(name + "#" + age + "#" + phone + "#" + type);

                sw.Close();
                fs.Close();

                MessageBox.Show("Member Added Successfully!");

                MemberName.Clear();
                MemberAge.Clear();
                MemberPhone.Clear();
                MembershipType.Clear();
            }
        }

        private void Display_Click(object sender, EventArgs e)
        {
            FileStream fs = new FileStream(fileName, FileMode.Open);
            StreamReader sr = new StreamReader(fs);

            string line;
            string data = "";

            while ((line = sr.ReadLine()) != null)
            {
                string[] arr = line.Split('#');
                data += "Name: " + arr[0] +
                        " | Age: " + arr[1] +
                        " | Phone: " + arr[2] +
                        " | Type: " + arr[3] + "\n";
            }

            sr.Close();
            fs.Close();

            if (data == "")
                MessageBox.Show("No Members Found");
            else
                MessageBox.Show(data);
        }

        private void Search_Click(object sender, EventArgs e)
        {
            string key = MemberName.Text;

            if (key == "")
            {
                MessageBox.Show("Enter the member name to search");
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
                        "\nAge: " + arr[1] +
                        "\nPhone: " + arr[2] +
                        "\nType: " + arr[3]
                    );
                    break;
                }
            }

            sr.Close();
            fs.Close();

            if (!found)
                MessageBox.Show("Member Not Found");
        }

        private void Delete_Click(object sender, EventArgs e)
        {
          
            string key = MemberName.Text;

            if (key == "")
            {
                MessageBox.Show("Enter the member name to delete");
                return;
            }

            FileStream fs1 = new FileStream(fileName, FileMode.Open);
            StreamReader sr = new StreamReader(fs1);

            FileStream fs2 = new FileStream("temp.txt", FileMode.Create);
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
            File.Move("temp.txt", fileName);

            if (deleted)
                MessageBox.Show("Member Deleted Successfully!");
            else
                MessageBox.Show("Member Not Found");
        }
    }
}
        
