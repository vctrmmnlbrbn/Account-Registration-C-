using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Account_Registration.StudentInfoClass;

namespace Account_Registration
{
    public partial class FrmConfirm : Form
    {
        private DelegateText DelProgram, DelLastName, DelFirstName, DelMiddleName, DelAddress;
        private DelegateNumber DelAge, DelNumContactNo, DelStudNo;
        public FrmConfirm()
        {
            InitializeComponent();
            DelProgram = new DelegateText(StudentInfoClass.GetProgram);
            DelLastName = new DelegateText(StudentInfoClass.GetLastName);
            DelFirstName = new DelegateText(StudentInfoClass.GetFirstName);
            DelMiddleName = new DelegateText(StudentInfoClass.GetMiddleName);
            DelAddress = new DelegateText(StudentInfoClass.GetAddress);
            DelAge = new DelegateNumber(StudentInfoClass.GetAge);
            DelNumContactNo = new DelegateNumber(StudentInfoClass.GetContactNo);
            DelStudNo = new DelegateNumber(StudentInfoClass.GetStudentNo);

            student_number.Text = DelStudNo(StudentInfoClass.StudentNo).ToString();
            first_name.Text = DelFirstName(StudentInfoClass.FirstName);
            last_name.Text = DelLastName(StudentInfoClass.LastName);
            middle_name.Text = DelMiddleName(StudentInfoClass.MiddleName);
            address_details.Text = DelAddress(StudentInfoClass.Address);
            program.Text = DelProgram(StudentInfoClass.Program);
            age_num.Text = DelAge(StudentInfoClass.Age).ToString();
            contact_num.Text = DelNumContactNo(StudentInfoClass.ContactNo).ToString();



        }
        private void submitBtn_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();


        }

        private void FrmConfirm_Load(object sender, EventArgs e)
        {

        }
    }
}
