using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp2
{
    public partial class frmConfirmation : Form
    {
        
        public frmConfirmation()
        {
            InitializeComponent();
        }
        private void frmConfirmation_Load(object sender, EventArgs e)
        {
            lblStudentNo.Text = StudentInformationClass.SetStudentNo.ToString();
            lblName.Text = StudentInformationClass.SetFullName;
            lblProgram.Text = StudentInformationClass.SetProgram;
            lblBirthday.Text = StudentInformationClass.SetBirthDay;
            lblGender.Text = StudentInformationClass.SetGender;
            lblContactNo.Text = StudentInformationClass.SetContactNo.ToString();
            lblAge.Text = StudentInformationClass.SetAge.ToString();
        }
        private void button1_Click(object sender, EventArgs e)
        {

        } 
    }
}

//Gin include ko lang eagi kara do class ma'am, agod isang file lang
public class StudentInformationClass
{
    public static long SetStudentNo, SetContactNo = 0;
    public static int SetAge = 0;
    public static string SetProgram, SetGender, SetBirthDay, SetFullName = " ";
}