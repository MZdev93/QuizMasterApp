namespace QuizMasterApp
{
    partial class QuestionForm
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
            this.TB_QuestionString = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.BTN_QuestionFormCreate = new System.Windows.Forms.Button();
            this.BTN_QuestionFormUpdate = new System.Windows.Forms.Button();
            this.LBL_QuestionID = new System.Windows.Forms.Label();
            this.TB_Answer1 = new System.Windows.Forms.TextBox();
            this.TB_Answer3 = new System.Windows.Forms.TextBox();
            this.TB_Answer2 = new System.Windows.Forms.TextBox();
            this.TB_Answer4 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.CB_Answer1 = new System.Windows.Forms.CheckBox();
            this.CB_Answer2 = new System.Windows.Forms.CheckBox();
            this.CB_Answer3 = new System.Windows.Forms.CheckBox();
            this.CB_Answer4 = new System.Windows.Forms.CheckBox();
            this.CB_QuestionFormCategory = new System.Windows.Forms.ComboBox();
            this.CB_QuestionFormDifficulty = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // TB_QuestionString
            // 
            this.TB_QuestionString.Location = new System.Drawing.Point(151, 62);
            this.TB_QuestionString.Name = "TB_QuestionString";
            this.TB_QuestionString.Size = new System.Drawing.Size(305, 27);
            this.TB_QuestionString.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(38, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "QuestionString";
            // 
            // BTN_QuestionFormCreate
            // 
            this.BTN_QuestionFormCreate.Location = new System.Drawing.Point(51, 360);
            this.BTN_QuestionFormCreate.Name = "BTN_QuestionFormCreate";
            this.BTN_QuestionFormCreate.Size = new System.Drawing.Size(94, 29);
            this.BTN_QuestionFormCreate.TabIndex = 2;
            this.BTN_QuestionFormCreate.Text = "Create";
            this.BTN_QuestionFormCreate.UseVisualStyleBackColor = true;
            this.BTN_QuestionFormCreate.Click += new System.EventHandler(this.BTN_QuestionFormCreate_Click);
            // 
            // BTN_QuestionFormUpdate
            // 
            this.BTN_QuestionFormUpdate.Location = new System.Drawing.Point(446, 360);
            this.BTN_QuestionFormUpdate.Name = "BTN_QuestionFormUpdate";
            this.BTN_QuestionFormUpdate.Size = new System.Drawing.Size(94, 29);
            this.BTN_QuestionFormUpdate.TabIndex = 3;
            this.BTN_QuestionFormUpdate.Text = "Update";
            this.BTN_QuestionFormUpdate.UseVisualStyleBackColor = true;
            this.BTN_QuestionFormUpdate.Click += new System.EventHandler(this.BTN_QuestionFormUpdate_Click);
            // 
            // LBL_QuestionID
            // 
            this.LBL_QuestionID.AutoSize = true;
            this.LBL_QuestionID.Location = new System.Drawing.Point(282, 23);
            this.LBL_QuestionID.Name = "LBL_QuestionID";
            this.LBL_QuestionID.Size = new System.Drawing.Size(15, 20);
            this.LBL_QuestionID.TabIndex = 4;
            this.LBL_QuestionID.Text = "-";
            // 
            // TB_Answer1
            // 
            this.TB_Answer1.Location = new System.Drawing.Point(151, 104);
            this.TB_Answer1.Name = "TB_Answer1";
            this.TB_Answer1.Size = new System.Drawing.Size(305, 27);
            this.TB_Answer1.TabIndex = 5;
            // 
            // TB_Answer3
            // 
            this.TB_Answer3.Location = new System.Drawing.Point(151, 190);
            this.TB_Answer3.Name = "TB_Answer3";
            this.TB_Answer3.Size = new System.Drawing.Size(305, 27);
            this.TB_Answer3.TabIndex = 6;
            // 
            // TB_Answer2
            // 
            this.TB_Answer2.Location = new System.Drawing.Point(151, 147);
            this.TB_Answer2.Name = "TB_Answer2";
            this.TB_Answer2.Size = new System.Drawing.Size(305, 27);
            this.TB_Answer2.TabIndex = 7;
            // 
            // TB_Answer4
            // 
            this.TB_Answer4.Location = new System.Drawing.Point(151, 233);
            this.TB_Answer4.Name = "TB_Answer4";
            this.TB_Answer4.Size = new System.Drawing.Size(305, 27);
            this.TB_Answer4.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(72, 111);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "Answer 1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(72, 154);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 20);
            this.label3.TabIndex = 10;
            this.label3.Text = "Answer 2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(72, 193);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 20);
            this.label4.TabIndex = 11;
            this.label4.Text = "Answer 3";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(72, 240);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 20);
            this.label5.TabIndex = 12;
            this.label5.Text = "Answer 4";
            // 
            // CB_Answer1
            // 
            this.CB_Answer1.AutoSize = true;
            this.CB_Answer1.Location = new System.Drawing.Point(475, 106);
            this.CB_Answer1.Name = "CB_Answer1";
            this.CB_Answer1.Size = new System.Drawing.Size(89, 24);
            this.CB_Answer1.TabIndex = 13;
            this.CB_Answer1.Text = "IsAnswer";
            this.CB_Answer1.UseVisualStyleBackColor = true;
            // 
            // CB_Answer2
            // 
            this.CB_Answer2.AutoSize = true;
            this.CB_Answer2.Location = new System.Drawing.Point(475, 150);
            this.CB_Answer2.Name = "CB_Answer2";
            this.CB_Answer2.Size = new System.Drawing.Size(89, 24);
            this.CB_Answer2.TabIndex = 14;
            this.CB_Answer2.Text = "IsAnswer";
            this.CB_Answer2.UseVisualStyleBackColor = true;
            // 
            // CB_Answer3
            // 
            this.CB_Answer3.AutoSize = true;
            this.CB_Answer3.Location = new System.Drawing.Point(475, 193);
            this.CB_Answer3.Name = "CB_Answer3";
            this.CB_Answer3.Size = new System.Drawing.Size(89, 24);
            this.CB_Answer3.TabIndex = 15;
            this.CB_Answer3.Text = "IsAnswer";
            this.CB_Answer3.UseVisualStyleBackColor = true;
            // 
            // CB_Answer4
            // 
            this.CB_Answer4.AutoSize = true;
            this.CB_Answer4.Location = new System.Drawing.Point(475, 236);
            this.CB_Answer4.Name = "CB_Answer4";
            this.CB_Answer4.Size = new System.Drawing.Size(89, 24);
            this.CB_Answer4.TabIndex = 16;
            this.CB_Answer4.Text = "IsAnswer";
            this.CB_Answer4.UseVisualStyleBackColor = true;
            // 
            // CB_QuestionFormCategory
            // 
            this.CB_QuestionFormCategory.FormattingEnabled = true;
            this.CB_QuestionFormCategory.Items.AddRange(new object[] {
            "Science",
            "History",
            "Sports",
            "Logic"});
            this.CB_QuestionFormCategory.Location = new System.Drawing.Point(151, 276);
            this.CB_QuestionFormCategory.Name = "CB_QuestionFormCategory";
            this.CB_QuestionFormCategory.Size = new System.Drawing.Size(151, 28);
            this.CB_QuestionFormCategory.TabIndex = 17;
            // 
            // CB_QuestionFormDifficulty
            // 
            this.CB_QuestionFormDifficulty.FormattingEnabled = true;
            this.CB_QuestionFormDifficulty.Items.AddRange(new object[] {
            "Easy",
            "Normal",
            "Hard"});
            this.CB_QuestionFormDifficulty.Location = new System.Drawing.Point(151, 319);
            this.CB_QuestionFormDifficulty.Name = "CB_QuestionFormDifficulty";
            this.CB_QuestionFormDifficulty.Size = new System.Drawing.Size(151, 28);
            this.CB_QuestionFormDifficulty.TabIndex = 18;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(72, 279);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 20);
            this.label6.TabIndex = 19;
            this.label6.Text = "Category";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(72, 322);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(69, 20);
            this.label7.TabIndex = 20;
            this.label7.Text = "Difficulty";
            // 
            // QuestionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(764, 453);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.CB_QuestionFormDifficulty);
            this.Controls.Add(this.CB_QuestionFormCategory);
            this.Controls.Add(this.CB_Answer4);
            this.Controls.Add(this.CB_Answer3);
            this.Controls.Add(this.CB_Answer2);
            this.Controls.Add(this.CB_Answer1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TB_Answer4);
            this.Controls.Add(this.TB_Answer2);
            this.Controls.Add(this.TB_Answer3);
            this.Controls.Add(this.TB_Answer1);
            this.Controls.Add(this.LBL_QuestionID);
            this.Controls.Add(this.BTN_QuestionFormUpdate);
            this.Controls.Add(this.BTN_QuestionFormCreate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TB_QuestionString);
            this.Name = "QuestionForm";
            this.Text = "QuestionForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private TextBox TB_QuestionString;
        private Label label1;
        private Button BTN_QuestionFormCreate;
        private Button BTN_QuestionFormUpdate;
        private Label LBL_QuestionID;
        private TextBox TB_Answer1;
        private TextBox TB_Answer3;
        private TextBox TB_Answer2;
        private TextBox TB_Answer4;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private CheckBox CB_Answer1;
        private CheckBox CB_Answer2;
        private CheckBox CB_Answer3;
        private CheckBox CB_Answer4;
        private ComboBox CB_QuestionFormCategory;
        private ComboBox CB_QuestionFormDifficulty;
        private Label label6;
        private Label label7;
    }
}