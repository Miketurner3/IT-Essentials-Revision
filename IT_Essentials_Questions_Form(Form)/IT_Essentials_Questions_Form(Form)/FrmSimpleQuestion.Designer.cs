namespace IT_Essentials_Questions_Form_Form_
{
    partial class FrmSimpleQuestion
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSimpleQuestion));
            this.LblQuestion = new System.Windows.Forms.Label();
            this.BtnFinish = new System.Windows.Forms.Button();
            this.flowAnswers = new System.Windows.Forms.FlowLayoutPanel();
            this.LblExplanation = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // LblQuestion
            // 
            this.LblQuestion.AutoSize = true;
            this.LblQuestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblQuestion.Location = new System.Drawing.Point(7, 9);
            this.LblQuestion.MaximumSize = new System.Drawing.Size(1260, 0);
            this.LblQuestion.Name = "LblQuestion";
            this.LblQuestion.Size = new System.Drawing.Size(1260, 75);
            this.LblQuestion.TabIndex = 0;
            this.LblQuestion.Text = resources.GetString("LblQuestion.Text");
            this.LblQuestion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BtnFinish
            // 
            this.BtnFinish.Location = new System.Drawing.Point(1143, 550);
            this.BtnFinish.Name = "BtnFinish";
            this.BtnFinish.Size = new System.Drawing.Size(123, 60);
            this.BtnFinish.TabIndex = 1;
            this.BtnFinish.Text = "Submit";
            this.BtnFinish.UseVisualStyleBackColor = true;
            this.BtnFinish.Click += new System.EventHandler(this.BtnFinish_Click);
            // 
            // flowAnswers
            // 
            this.flowAnswers.Location = new System.Drawing.Point(12, 111);
            this.flowAnswers.Name = "flowAnswers";
            this.flowAnswers.Size = new System.Drawing.Size(775, 493);
            this.flowAnswers.TabIndex = 2;
            // 
            // LblExplanation
            // 
            this.LblExplanation.AutoSize = true;
            this.LblExplanation.Location = new System.Drawing.Point(816, 111);
            this.LblExplanation.MaximumSize = new System.Drawing.Size(440, 0);
            this.LblExplanation.Name = "LblExplanation";
            this.LblExplanation.Size = new System.Drawing.Size(438, 64);
            this.LblExplanation.TabIndex = 3;
            this.LblExplanation.Text = resources.GetString("LblExplanation.Text");
            // 
            // FrmSimpleQuestion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1274, 616);
            this.Controls.Add(this.LblExplanation);
            this.Controls.Add(this.flowAnswers);
            this.Controls.Add(this.BtnFinish);
            this.Controls.Add(this.LblQuestion);
            this.Name = "FrmSimpleQuestion";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FrmSimpleQuestion_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblQuestion;
        private System.Windows.Forms.Button BtnFinish;
        private System.Windows.Forms.FlowLayoutPanel flowAnswers;
        private System.Windows.Forms.Label LblExplanation;
    }
}