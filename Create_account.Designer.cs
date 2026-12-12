namespace DifferentialEquationGrapherPrototype
{
    partial class Create_account
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Username = new TextBox();
            Password = new TextBox();
            Confirm_password = new TextBox();
            DateOfBirth = new TextBox();
            Email = new TextBox();
            label1 = new Label();
            Error_message = new Label();
            Enter = new Button();
            SuspendLayout();
            // 
            // Username
            // 
            Username.Location = new Point(24, 76);
            Username.Name = "Username";
            Username.Size = new Size(707, 27);
            Username.TabIndex = 0;
            Username.Text = "Enter Username:";
            // 
            // Password
            // 
            Password.Location = new Point(24, 137);
            Password.Name = "Password";
            Password.Size = new Size(704, 27);
            Password.TabIndex = 1;
            Password.Text = "Enter Password:";
            // 
            // Confirm_password
            // 
            Confirm_password.Location = new Point(28, 205);
            Confirm_password.Name = "Confirm_password";
            Confirm_password.Size = new Size(703, 27);
            Confirm_password.TabIndex = 2;
            Confirm_password.Text = "Re-enter password:";
            // 
            // DateOfBirth
            // 
            DateOfBirth.Location = new Point(26, 285);
            DateOfBirth.Name = "DateOfBirth";
            DateOfBirth.Size = new Size(707, 27);
            DateOfBirth.TabIndex = 3;
            // 
            // Email
            // 
            Email.Location = new Point(26, 354);
            Email.Name = "Email";
            Email.Size = new Size(700, 27);
            Email.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 20);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 5;
            label1.Text = "label1";
            // 
            // Error_message
            // 
            Error_message.AutoSize = true;
            Error_message.Location = new Point(28, 405);
            Error_message.Name = "Error_message";
            Error_message.Size = new Size(44, 20);
            Error_message.TabIndex = 6;
            Error_message.Text = "Error:";
            // 
            // Enter
            // 
            Enter.Location = new Point(517, 399);
            Enter.Name = "Enter";
            Enter.Size = new Size(243, 34);
            Enter.TabIndex = 7;
            Enter.Text = "Enter";
            Enter.UseVisualStyleBackColor = true;
            // 
            // Create_account
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Enter);
            Controls.Add(Error_message);
            Controls.Add(label1);
            Controls.Add(Email);
            Controls.Add(DateOfBirth);
            Controls.Add(Confirm_password);
            Controls.Add(Password);
            Controls.Add(Username);
            Name = "Create_account";
            Text = "Create_account";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Username;
        private TextBox Password;
        private TextBox Confirm_password;
        private TextBox DateOfBirth;
        private TextBox Email;
        private Label label1;
        private Label Error_message;
        private Button Enter;
    }
}