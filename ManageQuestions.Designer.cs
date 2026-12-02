namespace QuizMasterApp
{
    partial class ManageQuestions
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
            this.DGV_ManageQuestions = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.BTN_ManageQuestionsCreate = new System.Windows.Forms.Button();
            this.BTN_ManageQuestionsUpdate = new System.Windows.Forms.Button();
            this.BTN_ManageQuestionsDelete = new System.Windows.Forms.Button();
            this.BTN_ManageQuestionsBack = new System.Windows.Forms.Button();
            this.CB_ManageQuestionsCategory = new System.Windows.Forms.ComboBox();
            this.CB_ManageQuestionsDifficulty = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_ManageQuestions)).BeginInit();
            this.SuspendLayout();
            // 
            // DGV_ManageQuestions
            // 
            this.DGV_ManageQuestions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_ManageQuestions.Location = new System.Drawing.Point(4, 141);
            this.DGV_ManageQuestions.MultiSelect = false;
            this.DGV_ManageQuestions.Name = "DGV_ManageQuestions";
            this.DGV_ManageQuestions.RowHeadersWidth = 51;
            this.DGV_ManageQuestions.RowTemplate.Height = 29;
            this.DGV_ManageQuestions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_ManageQuestions.Size = new System.Drawing.Size(784, 188);
            this.DGV_ManageQuestions.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(273, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Manage questions";
            // 
            // BTN_ManageQuestionsCreate
            // 
            this.BTN_ManageQuestionsCreate.Location = new System.Drawing.Point(223, 373);
            this.BTN_ManageQuestionsCreate.Name = "BTN_ManageQuestionsCreate";
            this.BTN_ManageQuestionsCreate.Size = new System.Drawing.Size(94, 29);
            this.BTN_ManageQuestionsCreate.TabIndex = 2;
            this.BTN_ManageQuestionsCreate.Text = "Create";
            this.BTN_ManageQuestionsCreate.UseVisualStyleBackColor = true;
            this.BTN_ManageQuestionsCreate.Click += new System.EventHandler(this.BTN_ManageQuestionsCreate_Click);
            // 
            // BTN_ManageQuestionsUpdate
            // 
            this.BTN_ManageQuestionsUpdate.Location = new System.Drawing.Point(375, 373);
            this.BTN_ManageQuestionsUpdate.Name = "BTN_ManageQuestionsUpdate";
            this.BTN_ManageQuestionsUpdate.Size = new System.Drawing.Size(94, 29);
            this.BTN_ManageQuestionsUpdate.TabIndex = 3;
            this.BTN_ManageQuestionsUpdate.Text = "Update";
            this.BTN_ManageQuestionsUpdate.UseVisualStyleBackColor = true;
            this.BTN_ManageQuestionsUpdate.Click += new System.EventHandler(this.BTN_ManageQuestionsUpdate_Click);
            // 
            // BTN_ManageQuestionsDelete
            // 
            this.BTN_ManageQuestionsDelete.Location = new System.Drawing.Point(515, 373);
            this.BTN_ManageQuestionsDelete.Name = "BTN_ManageQuestionsDelete";
            this.BTN_ManageQuestionsDelete.Size = new System.Drawing.Size(94, 29);
            this.BTN_ManageQuestionsDelete.TabIndex = 4;
            this.BTN_ManageQuestionsDelete.Text = "Delete";
            this.BTN_ManageQuestionsDelete.UseVisualStyleBackColor = true;
            this.BTN_ManageQuestionsDelete.Click += new System.EventHandler(this.BTN_ManageQuestionsDelete_Click);
            // 
            // BTN_ManageQuestionsBack
            // 
            this.BTN_ManageQuestionsBack.Location = new System.Drawing.Point(39, 28);
            this.BTN_ManageQuestionsBack.Name = "BTN_ManageQuestionsBack";
            this.BTN_ManageQuestionsBack.Size = new System.Drawing.Size(94, 29);
            this.BTN_ManageQuestionsBack.TabIndex = 5;
            this.BTN_ManageQuestionsBack.Text = "Back";
            this.BTN_ManageQuestionsBack.UseVisualStyleBackColor = true;
            this.BTN_ManageQuestionsBack.Click += new System.EventHandler(this.BTN_ManageQuestionsBack_Click);
            // 
            // CB_ManageQuestionsCategory
            // 
            this.CB_ManageQuestionsCategory.FormattingEnabled = true;
            this.CB_ManageQuestionsCategory.Items.AddRange(new object[] {
            "Science",
            "History",
            "Sports",
            "Logic"});
            this.CB_ManageQuestionsCategory.Location = new System.Drawing.Point(464, 55);
            this.CB_ManageQuestionsCategory.Name = "CB_ManageQuestionsCategory";
            this.CB_ManageQuestionsCategory.Size = new System.Drawing.Size(151, 28);
            this.CB_ManageQuestionsCategory.TabIndex = 6;
            // 
            // CB_ManageQuestionsDifficulty
            // 
            this.CB_ManageQuestionsDifficulty.FormattingEnabled = true;
            this.CB_ManageQuestionsDifficulty.Items.AddRange(new object[] {
            "Easy",
            "Normal",
            "Hard"});
            this.CB_ManageQuestionsDifficulty.Location = new System.Drawing.Point(621, 55);
            this.CB_ManageQuestionsDifficulty.Name = "CB_ManageQuestionsDifficulty";
            this.CB_ManageQuestionsDifficulty.Size = new System.Drawing.Size(151, 28);
            this.CB_ManageQuestionsDifficulty.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(511, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 20);
            this.label2.TabIndex = 8;
            this.label2.Text = "Category";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(662, 32);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 20);
            this.label3.TabIndex = 9;
            this.label3.Text = "Difficulty";
            // 
            // ManageQuestions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.CB_ManageQuestionsDifficulty);
            this.Controls.Add(this.CB_ManageQuestionsCategory);
            this.Controls.Add(this.BTN_ManageQuestionsBack);
            this.Controls.Add(this.BTN_ManageQuestionsDelete);
            this.Controls.Add(this.BTN_ManageQuestionsUpdate);
            this.Controls.Add(this.BTN_ManageQuestionsCreate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.DGV_ManageQuestions);
            this.Name = "ManageQuestions";
            this.Text = "ManageQuestions";
            this.Activated += new System.EventHandler(this.ManageQuestions_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_ManageQuestions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DataGridView DGV_ManageQuestions;
        private Label label1;
        private Button BTN_ManageQuestionsCreate;
        private Button BTN_ManageQuestionsUpdate;
        private Button BTN_ManageQuestionsDelete;
        private Button BTN_ManageQuestionsBack;
        private ComboBox CB_ManageQuestionsCategory;
        private ComboBox CB_ManageQuestionsDifficulty;
        private Label label2;
        private Label label3;
    }
}