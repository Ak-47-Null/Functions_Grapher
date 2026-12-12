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
            username_box = new TextBox();
            password_box = new TextBox();
            confirm_password_box = new TextBox();
            dob_box = new TextBox();
            email_box = new TextBox();
            title_label = new Label();
            error_msg_label = new Label();
            create_acnt_btn = new Button();
            SuspendLayout();
            // 
            // username_box
            // 
            username_box.Location = new Point(24, 76);
            username_box.Name = "username_box";
            username_box.Size = new Size(707, 27);
            username_box.TabIndex = 0;
            username_box.Text = "Enter Username:";
            // 
            // password_box
            // 
            password_box.Location = new Point(24, 137);
            password_box.Name = "password_box";
            password_box.Size = new Size(704, 27);
            password_box.TabIndex = 1;
            password_box.Text = "Enter Password:";
            // 
            // confirm_password_box
            // 
            confirm_password_box.Location = new Point(28, 205);
            confirm_password_box.Name = "confirm_password_box";
            confirm_password_box.Size = new Size(703, 27);
            confirm_password_box.TabIndex = 2;
            confirm_password_box.Text = "Re-enter password:";
            // 
            // dob_box
            // 
            dob_box.Location = new Point(26, 285);
            dob_box.Name = "dob_box";
            dob_box.PlaceholderText = "DoB:";
            dob_box.Size = new Size(707, 27);
            dob_box.TabIndex = 3;
            // 
            // email_box
            // 
            email_box.Location = new Point(26, 354);
            email_box.Name = "email_box";
            email_box.PlaceholderText = "Email:";
            email_box.Size = new Size(700, 27);
            email_box.TabIndex = 4;
            // 
            // title_label
            // 
            title_label.AutoSize = true;
            title_label.Location = new Point(21, 20);
            title_label.Name = "title_label";
            title_label.Size = new Size(106, 20);
            title_label.TabIndex = 5;
            title_label.Text = "CreateAccount";
            // 
            // error_msg_label
            // 
            error_msg_label.AutoSize = true;
            error_msg_label.Location = new Point(28, 405);
            error_msg_label.Name = "error_msg_label";
            error_msg_label.Size = new Size(44, 20);
            error_msg_label.TabIndex = 6;
            error_msg_label.Text = "Error:";
            // 
            // create_acnt_btn
            // 
            create_acnt_btn.Location = new Point(517, 399);
            create_acnt_btn.Name = "create_acnt_btn";
            create_acnt_btn.Size = new Size(243, 34);
            create_acnt_btn.TabIndex = 7;
            create_acnt_btn.Text = "Create account";
            create_acnt_btn.UseVisualStyleBackColor = true;
            // 
            // Create_account
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(create_acnt_btn);
            Controls.Add(error_msg_label);
            Controls.Add(title_label);
            Controls.Add(email_box);
            Controls.Add(dob_box);
            Controls.Add(confirm_password_box);
            Controls.Add(password_box);
            Controls.Add(username_box);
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
        private Label CreateAccount;
        private Label Error_message;
        private Button create_acnt_btn;
        private TextBox username_button;
        private Label title_label;
        private TextBox username_box;
        private TextBox password_box;
        private TextBox confirm_password_box;
        private TextBox dob_box;
        private TextBox email_box;
        private Label error_msg_label;
    }
}