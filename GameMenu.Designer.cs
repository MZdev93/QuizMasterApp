namespace QuizMasterApp
{
    partial class GameMenu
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.labelQuestion = new System.Windows.Forms.Label();
            this.BTN_Answer_1 = new System.Windows.Forms.Button();
            this.BTN_Answer_2 = new System.Windows.Forms.Button();
            this.BTN_Answer_3 = new System.Windows.Forms.Button();
            this.BTN_Answer_4 = new System.Windows.Forms.Button();
            this.BTN_Start = new System.Windows.Forms.Button();
            this.GameTimer = new System.Windows.Forms.Timer(this.components);
            this.LBL_GameTimer = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(345, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Game";
            // 
            // labelQuestion
            // 
            this.labelQuestion.AutoSize = true;
            this.labelQuestion.Location = new System.Drawing.Point(335, 68);
            this.labelQuestion.Name = "labelQuestion";
            this.labelQuestion.Size = new System.Drawing.Size(68, 20);
            this.labelQuestion.TabIndex = 1;
            this.labelQuestion.Text = "Question";
            // 
            // BTN_Answer_1
            // 
            this.BTN_Answer_1.Location = new System.Drawing.Point(239, 211);
            this.BTN_Answer_1.Name = "BTN_Answer_1";
            this.BTN_Answer_1.Size = new System.Drawing.Size(94, 29);
            this.BTN_Answer_1.TabIndex = 2;
            this.BTN_Answer_1.Text = "Answer 1";
            this.BTN_Answer_1.UseVisualStyleBackColor = true;
            this.BTN_Answer_1.Click += new System.EventHandler(this.BTN_Answer_1_Click);
            // 
            // BTN_Answer_2
            // 
            this.BTN_Answer_2.Location = new System.Drawing.Point(420, 211);
            this.BTN_Answer_2.Name = "BTN_Answer_2";
            this.BTN_Answer_2.Size = new System.Drawing.Size(94, 29);
            this.BTN_Answer_2.TabIndex = 3;
            this.BTN_Answer_2.Text = "Answer 2";
            this.BTN_Answer_2.UseVisualStyleBackColor = true;
            this.BTN_Answer_2.Click += new System.EventHandler(this.BTN_Answer_2_Click);
            // 
            // BTN_Answer_3
            // 
            this.BTN_Answer_3.Location = new System.Drawing.Point(239, 298);
            this.BTN_Answer_3.Name = "BTN_Answer_3";
            this.BTN_Answer_3.Size = new System.Drawing.Size(94, 29);
            this.BTN_Answer_3.TabIndex = 4;
            this.BTN_Answer_3.Text = "Answer 3";
            this.BTN_Answer_3.UseVisualStyleBackColor = true;
            this.BTN_Answer_3.Click += new System.EventHandler(this.BTN_Answer_3_Click);
            // 
            // BTN_Answer_4
            // 
            this.BTN_Answer_4.Location = new System.Drawing.Point(420, 298);
            this.BTN_Answer_4.Name = "BTN_Answer_4";
            this.BTN_Answer_4.Size = new System.Drawing.Size(94, 29);
            this.BTN_Answer_4.TabIndex = 5;
            this.BTN_Answer_4.Text = "Answer 4";
            this.BTN_Answer_4.UseVisualStyleBackColor = true;
            this.BTN_Answer_4.Click += new System.EventHandler(this.BTN_Answer_4_Click);
            // 
            // BTN_Start
            // 
            this.BTN_Start.Location = new System.Drawing.Point(324, 386);
            this.BTN_Start.Name = "BTN_Start";
            this.BTN_Start.Size = new System.Drawing.Size(94, 29);
            this.BTN_Start.TabIndex = 6;
            this.BTN_Start.Text = "Start";
            this.BTN_Start.UseVisualStyleBackColor = true;
            this.BTN_Start.Click += new System.EventHandler(this.BTN_Start_Click);
            // 
            // GameTimer
            // 
            this.GameTimer.Interval = 1000;
            this.GameTimer.Tick += new System.EventHandler(this.GameTimer_Tick);
            // 
            // LBL_GameTimer
            // 
            this.LBL_GameTimer.AutoSize = true;
            this.LBL_GameTimer.Location = new System.Drawing.Point(360, 133);
            this.LBL_GameTimer.Name = "LBL_GameTimer";
            this.LBL_GameTimer.Size = new System.Drawing.Size(15, 20);
            this.LBL_GameTimer.TabIndex = 7;
            this.LBL_GameTimer.Text = "-";
            // 
            // GameMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.LBL_GameTimer);
            this.Controls.Add(this.BTN_Start);
            this.Controls.Add(this.BTN_Answer_4);
            this.Controls.Add(this.BTN_Answer_3);
            this.Controls.Add(this.BTN_Answer_2);
            this.Controls.Add(this.BTN_Answer_1);
            this.Controls.Add(this.labelQuestion);
            this.Controls.Add(this.label1);
            this.Name = "GameMenu";
            this.Text = "GameMenu";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private Label labelQuestion;
        private Button BTN_Answer_1;
        private Button BTN_Answer_2;
        private Button BTN_Answer_3;
        private Button BTN_Answer_4;
        private Button BTN_Start;
        private System.Windows.Forms.Timer GameTimer;
        private Label LBL_GameTimer;
        private TextBox TB_GameTimer;
    }
}