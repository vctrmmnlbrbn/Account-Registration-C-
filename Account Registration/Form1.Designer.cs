namespace Account_Registration
{
    partial class FrmRegistration
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            studentTbox = new TextBox();
            lastNameTbox = new TextBox();
            firstNameTbox = new TextBox();
            midNameTbox = new TextBox();
            ageTbox = new TextBox();
            contactTbox = new TextBox();
            NextButton = new Button();
            cbProgram = new ComboBox();
            addressTbox = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(130, 25);
            label1.TabIndex = 0;
            label1.Text = "Student No. :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(292, 9);
            label2.Name = "label2";
            label2.Size = new Size(101, 25);
            label2.TabIndex = 1;
            label2.Text = "Program :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(13, 81);
            label3.Name = "label3";
            label3.Size = new Size(114, 25);
            label3.TabIndex = 2;
            label3.Text = "Last Name :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(271, 81);
            label4.Name = "label4";
            label4.Size = new Size(122, 25);
            label4.TabIndex = 3;
            label4.Text = "First Name : ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(13, 153);
            label5.Name = "label5";
            label5.Size = new Size(57, 25);
            label5.TabIndex = 4;
            label5.Text = "Age :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(271, 153);
            label6.Name = "label6";
            label6.Size = new Size(118, 25);
            label6.TabIndex = 5;
            label6.Text = "Contact No:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(540, 81);
            label7.Name = "label7";
            label7.Size = new Size(141, 25);
            label7.TabIndex = 6;
            label7.Text = "Middle Name :";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(11, 224);
            label8.Name = "label8";
            label8.Size = new Size(98, 25);
            label8.TabIndex = 7;
            label8.Text = "Address : ";
            // 
            // studentTbox
            // 
            studentTbox.Font = new Font("Segoe UI", 12F);
            studentTbox.Location = new Point(13, 37);
            studentTbox.Multiline = true;
            studentTbox.Name = "studentTbox";
            studentTbox.Size = new Size(273, 31);
            studentTbox.TabIndex = 8;
            // 
            // lastNameTbox
            // 
            lastNameTbox.Font = new Font("Segoe UI", 12F);
            lastNameTbox.Location = new Point(14, 109);
            lastNameTbox.Multiline = true;
            lastNameTbox.Name = "lastNameTbox";
            lastNameTbox.Size = new Size(251, 31);
            lastNameTbox.TabIndex = 10;
            // 
            // firstNameTbox
            // 
            firstNameTbox.Font = new Font("Segoe UI", 12F);
            firstNameTbox.Location = new Point(271, 109);
            firstNameTbox.Multiline = true;
            firstNameTbox.Name = "firstNameTbox";
            firstNameTbox.Size = new Size(263, 31);
            firstNameTbox.TabIndex = 11;
            // 
            // midNameTbox
            // 
            midNameTbox.Font = new Font("Segoe UI", 12F);
            midNameTbox.Location = new Point(540, 109);
            midNameTbox.Multiline = true;
            midNameTbox.Name = "midNameTbox";
            midNameTbox.Size = new Size(249, 31);
            midNameTbox.TabIndex = 12;
            // 
            // ageTbox
            // 
            ageTbox.Font = new Font("Segoe UI", 12F);
            ageTbox.Location = new Point(13, 181);
            ageTbox.Multiline = true;
            ageTbox.Name = "ageTbox";
            ageTbox.Size = new Size(252, 31);
            ageTbox.TabIndex = 13;
            // 
            // contactTbox
            // 
            contactTbox.Font = new Font("Segoe UI", 12F);
            contactTbox.Location = new Point(271, 181);
            contactTbox.Multiline = true;
            contactTbox.Name = "contactTbox";
            contactTbox.Size = new Size(263, 31);
            contactTbox.TabIndex = 14;
            // 
            // NextButton
            // 
            NextButton.BackColor = SystemColors.ActiveBorder;
            NextButton.FlatStyle = FlatStyle.Flat;
            NextButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            NextButton.Location = new Point(324, 472);
            NextButton.Name = "NextButton";
            NextButton.Size = new Size(101, 36);
            NextButton.TabIndex = 16;
            NextButton.Text = "Next";
            NextButton.UseVisualStyleBackColor = false;
            NextButton.Click += NextButton_Click;
            // 
            // cbProgram
            // 
            cbProgram.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbProgram.FormattingEnabled = true;
            cbProgram.Location = new Point(292, 37);
            cbProgram.Name = "cbProgram";
            cbProgram.Size = new Size(389, 29);
            cbProgram.TabIndex = 17;
            // 
            // addressTbox
            // 
            addressTbox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addressTbox.Location = new Point(14, 252);
            addressTbox.Multiline = true;
            addressTbox.Name = "addressTbox";
            addressTbox.Size = new Size(774, 214);
            addressTbox.TabIndex = 18;
            // 
            // FrmRegistration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 520);
            Controls.Add(addressTbox);
            Controls.Add(cbProgram);
            Controls.Add(NextButton);
            Controls.Add(contactTbox);
            Controls.Add(ageTbox);
            Controls.Add(midNameTbox);
            Controls.Add(firstNameTbox);
            Controls.Add(lastNameTbox);
            Controls.Add(studentTbox);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmRegistration";
            Text = "FrmRegistration";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox studentTbox;
        private TextBox lastNameTbox;
        private TextBox firstNameTbox;
        private TextBox midNameTbox;
        private TextBox ageTbox;
        private TextBox contactTbox;
        private Button NextButton;
        private ComboBox cbProgram;
        private TextBox addressTbox;
    }
}
