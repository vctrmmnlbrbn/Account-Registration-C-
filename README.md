# Account Registration System

A simple Windows Forms Application written in C# for registering student information, confirming details, and saving them temporarily during the session.

# 📌 Features

Input form for student details:

Student Number

First Name, Last Name, Middle Name

Address

Age

Contact Number

Program (dropdown list)

Confirmation form that shows all entered details before final submission.

Use of delegates to pass and display student information.

Clearing of input fields after confirmation.

# 🛠️ Tech Stack

Language: C#

Framework: .NET Framework (WinForms)

IDE: Visual Studio

# 📂 Project Structure

FrmRegistration.cs → The main form where user enters details.

StudentInfoClass.cs → Holds student information (static variables + delegate methods).

FrmConfirm.cs → Displays student details using delegates before confirmation.

# ▶️ How It Works

User fills in all fields in Registration Form.

Clicking Next stores the details in StudentInfoClass.

The Confirm Form (FrmConfirm) opens and displays all the student information.

If confirmed, the dialog result clears the input fields.

🖼️ Example Flow

Enter student details →

Click "Next" →

Confirm details on new form →

Submit → Fields reset.

📌 Notes

Student info is stored temporarily in static variables. Data is cleared once the form is closed.

Delegates here are used mainly for learning purposes — they just echo values from StudentInfoClass.
