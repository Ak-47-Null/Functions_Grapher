namespace DifferentialEquationGrapherPrototype
{
    partial class Login_Form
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
            label1 = new Label();
            Username = new TextBox();
            Password = new TextBox();
            Enter = new Button();
            Create_account_button = new Button();
            Error_message = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 9);
            label1.Name = "label1";
            label1.Size = new Size(81, 60);
            label1.TabIndex = 0;
            label1.Text = "DEGrapher\r\nLogin\r\n\r\n";
            label1.Click += label1_Click;
            // 
            // Username
            // 
            Username.Location = new Point(33, 96);
            Username.Name = "Username";
            Username.Size = new Size(647, 27);
            Username.TabIndex = 1;
            // 
            // Password
            // 
            Password.Location = new Point(33, 173);
            Password.Name = "Password";
            Password.Size = new Size(639, 27);
            Password.TabIndex = 2;
            // 
            // Enter
            // 
            Enter.Location = new Point(565, 232);
            Enter.Name = "Enter";
            Enter.Size = new Size(118, 51);
            Enter.TabIndex = 3;
            Enter.Text = "Enter";
            Enter.UseVisualStyleBackColor = true;
            // 
            // Create_account_button
            // 
            Create_account_button.Location = new Point(46, 281);
            Create_account_button.Name = "Create_account_button";
            Create_account_button.Size = new Size(299, 91);
            Create_account_button.TabIndex = 4;
            Create_account_button.Text = "Create Account";
            Create_account_button.UseVisualStyleBackColor = true;
            // 
            // Error_message
            // 
            Error_message.AutoSize = true;
            Error_message.Location = new Point(64, 400);
            Error_message.Name = "Error_message";
            Error_message.Size = new Size(44, 20);
            Error_message.TabIndex = 5;
            Error_message.Text = "Error:";
            // 
            // Login_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Error_message);
            Controls.Add(Create_account_button);
            Controls.Add(Enter);
            Controls.Add(Password);
            Controls.Add(Username);
            Controls.Add(label1);
            Name = "Login_Form";
            Text = "Login_Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox Username;
        private TextBox Password;
        private Button Enter;
        private Button Create_account_button;
        private Label Error_message;
    }
}