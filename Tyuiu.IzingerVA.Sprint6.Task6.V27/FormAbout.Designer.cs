namespace Tyuiu.IzingerVA.Sprint6.Task6.V27
{
    partial class FormAbout
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelDeveloper_IVA = new Label();
            labelGroup_IVA = new Label();
            labelProgram_IVA = new Label();
            labelUniversity_IVA = new Label();
            labelUni_IVA = new Label();
            labelInternalName_IVA = new Label();
            buttonOK_IVA = new Button();
            SuspendLayout();

            labelDeveloper_IVA.AutoSize = true;
            labelDeveloper_IVA.Location = new Point(12, 9);
            labelDeveloper_IVA.Name = "labelDeveloper_IVA";
            labelDeveloper_IVA.Size = new Size(311, 20);
            labelDeveloper_IVA.TabIndex = 0;
            labelDeveloper_IVA.Text = "Разработчик: Изингер Владислав Александрович";

            labelGroup_IVA.AutoSize = true;
            labelGroup_IVA.Location = new Point(12, 29);
            labelGroup_IVA.Name = "labelGroup_IVA";
            labelGroup_IVA.Size = new Size(140, 20);
            labelGroup_IVA.TabIndex = 1;
            labelGroup_IVA.Text = "Группа: РППб-26-1";

            labelProgram_IVA.AutoSize = true;
            labelProgram_IVA.Location = new Point(12, 63);
            labelProgram_IVA.Name = "labelProgram_IVA";
            labelProgram_IVA.Size = new Size(387, 20);
            labelProgram_IVA.TabIndex = 2;
            labelProgram_IVA.Text = "Программа разработана в рамках изучения языка C#";

            labelUniversity_IVA.AutoSize = true;
            labelUniversity_IVA.Location = new Point(12, 118);
            labelUniversity_IVA.Name = "labelUniversity_IVA";
            labelUniversity_IVA.Size = new Size(357, 20);
            labelUniversity_IVA.TabIndex = 3;
            labelUniversity_IVA.Text = "Тюменский индустриальный университет (с) 2026";

            labelUni_IVA.AutoSize = true;
            labelUni_IVA.Location = new Point(12, 98);
            labelUni_IVA.Name = "labelUni_IVA";
            labelUni_IVA.Size = new Size(387, 20);
            labelUni_IVA.TabIndex = 4;
            labelUni_IVA.Text = "Институт математики и цифровых технологий (с) 2026";

            labelInternalName_IVA.AutoSize = true;
            labelInternalName_IVA.Location = new Point(12, 156);
            labelInternalName_IVA.Name = "labelInternalName_IVA";
            labelInternalName_IVA.Size = new Size(374, 20);
            labelInternalName_IVA.TabIndex = 5;
            labelInternalName_IVA.Text = "Внутреннее имя: Tyuiu.IzingerVA.Sprint6.Task6.V27";

            buttonOK_IVA.Location = new Point(305, 200);
            buttonOK_IVA.Name = "buttonOK_IVA";
            buttonOK_IVA.Size = new Size(94, 29);
            buttonOK_IVA.TabIndex = 6;
            buttonOK_IVA.Text = "OK";
            buttonOK_IVA.UseVisualStyleBackColor = true;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(412, 241);
            Controls.Add(buttonOK_IVA);
            Controls.Add(labelInternalName_IVA);
            Controls.Add(labelUni_IVA);
            Controls.Add(labelUniversity_IVA);
            Controls.Add(labelProgram_IVA);
            Controls.Add(labelGroup_IVA);
            Controls.Add(labelDeveloper_IVA);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelDeveloper_IVA;
        private Label labelGroup_IVA;
        private Label labelProgram_IVA;
        private Label labelUniversity_IVA;
        private Label labelUni_IVA;
        private Label labelInternalName_IVA;
        private Button buttonOK_IVA;
    }
}
