using System.Text.RegularExpressions;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        private string _FullName;
        private int _Age;
        private long _ContactNo, _StudentNo;
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            cbGender.Items.Add("Male");
            cbGender.Items.Add("Female");

            string[] ListOfProgram = new string[]
            {
                "BS Information Technology",
                "BS Computer Science",
                "BS Information Systems",
                "BS in Accountancy",
                "BS in Hospitality Management",
                "BS in Tourism Management"
            };
            for (int i = 0; i < 6; i++)
            {
                cbPrograms.Items.Add(ListOfProgram[i].ToString());
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                StudentInformationClass.SetFullName = FullName(txtLastName.Text, txtFirstName.Text, txtMiddleInitial.Text); 
                StudentInformationClass.SetStudentNo = StudentNumber(txtStudentNo.Text);
                StudentInformationClass.SetProgram = cbPrograms.Text;
                StudentInformationClass.SetGender = cbGender.Text;
                StudentInformationClass.SetContactNo = ContactNo(txtContactNo.Text);
                StudentInformationClass.SetAge = Age(txtAge.Text);
                StudentInformationClass.SetBirthDay = datePickerBirthday.Value.ToString("yyyy-MM-dd");

                frmConfirmation frm = new frmConfirmation();
                frm.ShowDialog();
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Invalid format: " + ex.Message);
            }
            catch (ArgumentNullException ex)
            {
                MessageBox.Show("Argument is null: " + ex.Message);
            }
            catch (OverflowException ex)
            {
                MessageBox.Show("Value is too large: " + ex.Message);
            }
            catch (IndexOutOfRangeException ex)
            {
                MessageBox.Show("Index is out of range: " + ex.Message);
            }
        }
        public long StudentNumber(string studNum)
        {
            if (long.TryParse(studNum, out _StudentNo))
            {
                return _StudentNo;
            }
            else
            {
                throw new FormatException("Student Number must be a number.");
            }
        }
        public long ContactNo(string Contact)
        {
            if (Regex.IsMatch(Contact, @"^[0-9]{10,11}$"))
            {
                _ContactNo = long.Parse(Contact);
                return _ContactNo;
            }
            else
            {
                throw new IndexOutOfRangeException("Contact number must be 10 or 11 digits.");
            }
        }
        public string FullName(string LastName, string FirstName, string MiddleInitial)
        {
            if (string.IsNullOrWhiteSpace(LastName) || string.IsNullOrWhiteSpace(FirstName))
            {
                throw new ArgumentNullException("Last name and First name cannot be empty.");
            }

            if (Regex.IsMatch(LastName, @"^[a-zA-Z]+$") && Regex.IsMatch(FirstName, @"^[a-zA-Z]+$"))
            {
                _FullName = LastName + ", " + FirstName + ", " + (string.IsNullOrWhiteSpace(MiddleInitial) ? "" : MiddleInitial);
                return _FullName;
            }
            else
            {
                throw new FormatException("Name must only contain letters.");
            }
        }
        public int Age(string age)
        {
            if (int.TryParse(age, out _Age))
            {
                if (_Age <= 0)
                {
                    throw new OverflowException("Age must be a positive number.");
                }
                return _Age;
            }
            else
            {
                throw new FormatException("Age must be a number.");
            }
        }
    }
}