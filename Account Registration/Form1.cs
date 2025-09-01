
namespace Account_Registration
{
    public partial class FrmRegistration : Form
    {

        public FrmRegistration()
        {
            InitializeComponent();
            string[] programs = { "Bachelor of Science in Information Technology",
                "Bachelor of Science in Computer Science",
                "Bacelor of Science in Computer Engineering",
                "Bachelor of Science in Information Systems",
                "Bachelor of Science in Information Technology"
            };

            foreach (string program in programs)
            {
                cbProgram.Items.Add(program);
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void NextButton_Click(object sender, EventArgs e)
        {
            StudentInfoClass.Program = cbProgram.Text.ToString();
            StudentInfoClass.FirstName = firstNameTbox.Text;
            StudentInfoClass.LastName = lastNameTbox.Text;
            StudentInfoClass.MiddleName = midNameTbox.Text;
            StudentInfoClass.Address = addressTbox.Text;
            StudentInfoClass.StudentNo = long.Parse(studentTbox.Text);
            StudentInfoClass.Age = long.Parse(ageTbox.Text);
            StudentInfoClass.ContactNo = long.Parse(contactTbox.Text);

            FrmConfirm frmConfirm = new FrmConfirm();
            if (frmConfirm.ShowDialog() == DialogResult.OK)
            {
                firstNameTbox.Text = "";
                lastNameTbox.Text = "";
                midNameTbox.Text = "";
                addressTbox.Text = "";
                ageTbox.Text = "";
                contactTbox.Text = "";
                studentTbox.Text = "";
                cbProgram.SelectedIndex = -1;
            }
            else
            {
                firstNameTbox.Text = "";
                lastNameTbox.Text = "";
                midNameTbox.Text = "";
                addressTbox.Text = "";
                ageTbox.Text = "";
                contactTbox.Text = "";
                studentTbox.Text = "";
                cbProgram.SelectedIndex = -1;
            }
            this.Close();
        }
    }
}
