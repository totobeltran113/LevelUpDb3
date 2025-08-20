namespace LevelUpDb3.Desktop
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
            btnImportarJson = new Button();
            btnImportarTxt = new Button();
            btnImportarXml = new Button();
            SuspendLayout();
            // 
            // btnImportarJson
            // 
            btnImportarJson.BackColor = Color.FromArgb(192, 0, 0);
            btnImportarJson.FlatAppearance.BorderColor = Color.ForestGreen;
            btnImportarJson.FlatAppearance.BorderSize = 3;
            btnImportarJson.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnImportarJson.Location = new Point(274, 86);
            btnImportarJson.Name = "btnImportarJson";
            btnImportarJson.Size = new Size(151, 58);
            btnImportarJson.TabIndex = 1;
            btnImportarJson.Text = "Importar JSON";
            btnImportarJson.UseVisualStyleBackColor = false;
            btnImportarJson.Click += btnImportarJson_Click;
            // 
            // btnImportarTxt
            // 
            btnImportarTxt.BackColor = Color.FromArgb(0, 192, 0);
            btnImportarTxt.FlatAppearance.BorderColor = Color.RoyalBlue;
            btnImportarTxt.FlatAppearance.BorderSize = 3;
            btnImportarTxt.Font = new Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnImportarTxt.Location = new Point(82, 86);
            btnImportarTxt.Name = "btnImportarTxt";
            btnImportarTxt.Size = new Size(150, 58);
            btnImportarTxt.TabIndex = 2;
            btnImportarTxt.Text = "Importar TXT";
            btnImportarTxt.UseVisualStyleBackColor = false;
            btnImportarTxt.Click += btnImportarTxt_Click;
            // 
            // btnImportarXml
            // 
            btnImportarXml.BackColor = Color.DodgerBlue;
            btnImportarXml.FlatAppearance.BorderColor = Color.Firebrick;
            btnImportarXml.Font = new Font("Arial", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnImportarXml.Location = new Point(458, 78);
            btnImportarXml.Name = "btnImportarXml";
            btnImportarXml.Size = new Size(137, 66);
            btnImportarXml.TabIndex = 3;
            btnImportarXml.Text = "Importar XML";
            btnImportarXml.UseVisualStyleBackColor = false;
            btnImportarXml.Click += btnImportarXml_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(btnImportarXml);
            Controls.Add(btnImportarTxt);
            Controls.Add(btnImportarJson);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button btnImportarJson;
        private Button btnImportarTxt;
        private Button btnImportarXml;
    }
}
