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
            title_label = new Label();
            username_box = new TextBox();
            password_box = new TextBox();
            login_btn = new Button();
            create_acnt_btn = new Button();
            error_msg_label = new Label();
            show_pwd_btn = new Button();
            SuspendLayout();
            // 
            // title_label
            // 
            title_label.AutoSize = true;
            title_label.Location = new Point(33, 9);
            title_label.Name = "title_label";
            title_label.Size = new Size(81, 60);
            title_label.TabIndex = 0;
            title_label.Text = "DEGrapher\r\nLogin\r\n\r\n";
            title_label.Click += label1_Click;
            // 
            // username_box
            // 
            username_box.Location = new Point(33, 96);
            username_box.Name = "username_box";
            username_box.PlaceholderText = "Enter username:";
            username_box.Size = new Size(647, 27);
            username_box.TabIndex = 1;
            // 
            // password_box
            // 
            password_box.Location = new Point(33, 173);
            password_box.Name = "password_box";
            password_box.PlaceholderText = "Enter password:";
            password_box.Size = new Size(639, 27);
            password_box.TabIndex = 2;
            // 
            // login_btn
            // 
            login_btn.Location = new Point(565, 232);
            login_btn.Name = "login_btn";
            login_btn.Size = new Size(118, 51);
            login_btn.TabIndex = 3;
            login_btn.Text = "Enter";
            login_btn.UseVisualStyleBackColor = true;
            // 
            // create_acnt_btn
            // 
            create_acnt_btn.Location = new Point(46, 281);
            create_acnt_btn.Name = "create_acnt_btn";
            create_acnt_btn.Size = new Size(299, 91);
            create_acnt_btn.TabIndex = 4;
            create_acnt_btn.Text = "Create Account";
            create_acnt_btn.UseVisualStyleBackColor = true;
            create_acnt_btn.Click += create_acnt_btn_Click;
            // 
            // error_msg_label
            // 
            error_msg_label.AutoSize = true;
            error_msg_label.Location = new Point(64, 400);
            error_msg_label.Name = "error_msg_label";
            error_msg_label.Size = new Size(44, 20);
            error_msg_label.TabIndex = 5;
            error_msg_label.Text = "Error:";
            // 
            // show_pwd_btn
            // 
            show_pwd_btn.Location = new Point(578, 171);
            show_pwd_btn.Name = "show_pwd_btn";
            show_pwd_btn.Size = new Size(94, 29);
            show_pwd_btn.TabIndex = 6;
            show_pwd_btn.Text = "Show👁️";
            show_pwd_btn.UseVisualStyleBackColor = true;
            show_pwd_btn.Click += show_pwd_btn_Click;
            // 
            // Login_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(show_pwd_btn);
            Controls.Add(error_msg_label);
            Controls.Add(create_acnt_btn);
            Controls.Add(login_btn);
            Controls.Add(password_box);
            Controls.Add(username_box);
            Controls.Add(title_label);
            Name = "Login_Form";
            Text = "Login_Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private Label title_label;
        private TextBox username_box;
        private TextBox password_box;
        private Button login_btn;
        private Button create_acnt_btn;
        private Label error_msg_label;
        private Button show_pwd_btn;
    }
}