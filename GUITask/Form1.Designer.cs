namespace GUITask
{
    partial class Form1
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
            txtNumberA = new TextBox();
            txtNumberB = new TextBox();
            txtNumberC = new TextBox();
            label2 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(168, 9);
            label1.Name = "label1";
            label1.Size = new Size(291, 25);
            label1.TabIndex = 0;
            label1.Text = "Введите 3 различных целых числа";
            // 
            // txtNumberA
            // 
            txtNumberA.Location = new Point(217, 58);
            txtNumberA.Name = "txtNumberA";
            txtNumberA.Size = new Size(150, 31);
            txtNumberA.TabIndex = 1;
            // 
            // txtNumberB
            // 
            txtNumberB.Location = new Point(217, 104);
            txtNumberB.Name = "txtNumberB";
            txtNumberB.Size = new Size(150, 31);
            txtNumberB.TabIndex = 2;
            // 
            // txtNumberC
            // 
            txtNumberC.Location = new Point(217, 151);
            txtNumberC.Name = "txtNumberC";
            txtNumberC.Size = new Size(150, 31);
            txtNumberC.TabIndex = 3;
            // 
            // label2
            // 
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(126, 199);
            button1.Name = "button1";
            button1.Size = new Size(370, 92);
            button1.TabIndex = 4;
            button1.Text = "Узнать самое большое, самое маленькое и среднее";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(607, 329);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(txtNumberC);
            Controls.Add(txtNumberB);
            Controls.Add(txtNumberA);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNumberA;
        private TextBox txtNumberB;
        private TextBox txtNumberC;
        private Label label2;
        private Button button1;
    }
}
