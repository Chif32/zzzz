namespace velik
{
    partial class card
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            mainTitle = new Label();
            label1 = new Label();
            Descrtiption = new Label();
            Manufac = new Label();
            label3 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Location = new Point(14, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(140, 122);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // mainTitle
            // 
            mainTitle.AutoSize = true;
            mainTitle.Location = new Point(169, 12);
            mainTitle.Name = "mainTitle";
            mainTitle.Size = new Size(0, 15);
            mainTitle.TabIndex = 1;
            mainTitle.Click += label1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(169, 36);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 2;
            label1.Text = "Описание:";
            label1.Click += label1_Click_1;
            // 
            // Descrtiption
            // 
            Descrtiption.AutoSize = true;
            Descrtiption.Location = new Point(240, 36);
            Descrtiption.Name = "Descrtiption";
            Descrtiption.Size = new Size(0, 15);
            Descrtiption.TabIndex = 3;
            // 
            // Manufac
            // 
            Manufac.AutoSize = true;
            Manufac.Location = new Point(270, 58);
            Manufac.Name = "Manufac";
            Manufac.Size = new Size(0, 15);
            Manufac.TabIndex = 5;
            Manufac.Click += label2_Click;
            // 
            // label3
            // 
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(100, 23);
            label3.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(169, 58);
            label2.Name = "label2";
            label2.Size = new Size(95, 15);
            label2.TabIndex = 7;
            label2.Text = "Производитель:";
            label2.Click += label2_Click_1;
            // 
            // card
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label2);
            Controls.Add(Manufac);
            Controls.Add(label3);
            Controls.Add(Descrtiption);
            Controls.Add(label1);
            Controls.Add(mainTitle);
            Controls.Add(panel1);
            Name = "card";
            Size = new Size(783, 150);
            Load += card_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label mainTitle;
        private Label label1;
        private Label Descrtiption;
        private Label Manufac;
        private Label label3;
        private Label label2;
    }
}
