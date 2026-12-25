namespace p57_Subiect22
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textBoxEtapa = new TextBox();
            textBoxGazda = new TextBox();
            textBoxOaspete = new TextBox();
            textBoxGoluriGazda = new TextBox();
            textBoxGoluriOaspete = new TextBox();
            buttonAddMeci = new Button();
            listBox1 = new ListBox();
            buttonAfisEchipe = new Button();
            button3 = new Button();
            textBoxCatareEhipa = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 36);
            label1.Name = "label1";
            label1.Size = new Size(166, 30);
            label1.TabIndex = 0;
            label1.Text = "Adaugare meci:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(29, 121);
            label2.Name = "label2";
            label2.Size = new Size(73, 30);
            label2.TabIndex = 1;
            label2.Text = "Etapa:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(29, 180);
            label3.Name = "label3";
            label3.Size = new Size(149, 30);
            label3.TabIndex = 2;
            label3.Text = "Echipa Gazda:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(29, 239);
            label4.Name = "label4";
            label4.Size = new Size(168, 30);
            label4.TabIndex = 3;
            label4.Text = "Echipa Oaspete:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(29, 298);
            label5.Name = "label5";
            label5.Size = new Size(247, 30);
            label5.TabIndex = 4;
            label5.Text = "Nr Goluri Echipa Gazda:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(29, 357);
            label6.Name = "label6";
            label6.Size = new Size(266, 30);
            label6.TabIndex = 5;
            label6.Text = "Nr Goluri Echipa Oaspete:";
            // 
            // textBoxEtapa
            // 
            textBoxEtapa.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            textBoxEtapa.Location = new Point(282, 130);
            textBoxEtapa.Name = "textBoxEtapa";
            textBoxEtapa.Size = new Size(171, 33);
            textBoxEtapa.TabIndex = 6;
            // 
            // textBoxGazda
            // 
            textBoxGazda.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            textBoxGazda.Location = new Point(184, 187);
            textBoxGazda.Name = "textBoxGazda";
            textBoxGazda.Size = new Size(269, 33);
            textBoxGazda.TabIndex = 7;
            // 
            // textBoxOaspete
            // 
            textBoxOaspete.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            textBoxOaspete.Location = new Point(203, 246);
            textBoxOaspete.Name = "textBoxOaspete";
            textBoxOaspete.Size = new Size(250, 33);
            textBoxOaspete.TabIndex = 8;
            // 
            // textBoxGoluriGazda
            // 
            textBoxGoluriGazda.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            textBoxGoluriGazda.Location = new Point(282, 307);
            textBoxGoluriGazda.Name = "textBoxGoluriGazda";
            textBoxGoluriGazda.Size = new Size(171, 33);
            textBoxGoluriGazda.TabIndex = 9;
            // 
            // textBoxGoluriOaspete
            // 
            textBoxGoluriOaspete.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            textBoxGoluriOaspete.Location = new Point(301, 364);
            textBoxGoluriOaspete.Name = "textBoxGoluriOaspete";
            textBoxGoluriOaspete.Size = new Size(152, 33);
            textBoxGoluriOaspete.TabIndex = 10;
            // 
            // buttonAddMeci
            // 
            buttonAddMeci.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAddMeci.Location = new Point(29, 433);
            buttonAddMeci.Name = "buttonAddMeci";
            buttonAddMeci.Size = new Size(424, 66);
            buttonAddMeci.TabIndex = 11;
            buttonAddMeci.Text = "Adaugare Meci";
            buttonAddMeci.UseVisualStyleBackColor = true;
            buttonAddMeci.Click += buttonAddMeci_Click;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(500, 217);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(433, 354);
            listBox1.TabIndex = 12;
            // 
            // buttonAfisEchipe
            // 
            buttonAfisEchipe.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAfisEchipe.Location = new Point(500, 36);
            buttonAfisEchipe.Name = "buttonAfisEchipe";
            buttonAfisEchipe.Size = new Size(433, 66);
            buttonAfisEchipe.TabIndex = 13;
            buttonAfisEchipe.Text = "Afisare echipe";
            buttonAfisEchipe.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(500, 121);
            button3.Name = "button3";
            button3.Size = new Size(262, 66);
            button3.TabIndex = 14;
            button3.Text = "Cutare";
            button3.UseVisualStyleBackColor = true;
            // 
            // textBoxCatareEhipa
            // 
            textBoxCatareEhipa.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            textBoxCatareEhipa.Location = new Point(781, 139);
            textBoxCatareEhipa.Name = "textBoxCatareEhipa";
            textBoxCatareEhipa.Size = new Size(152, 33);
            textBoxCatareEhipa.TabIndex = 15;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1028, 629);
            Controls.Add(textBoxCatareEhipa);
            Controls.Add(button3);
            Controls.Add(buttonAfisEchipe);
            Controls.Add(listBox1);
            Controls.Add(buttonAddMeci);
            Controls.Add(textBoxGoluriOaspete);
            Controls.Add(textBoxGoluriGazda);
            Controls.Add(textBoxOaspete);
            Controls.Add(textBoxGazda);
            Controls.Add(textBoxEtapa);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox textBoxEtapa;
        private TextBox textBoxGazda;
        private TextBox textBoxOaspete;
        private TextBox textBoxGoluriGazda;
        private TextBox textBoxGoluriOaspete;
        private Button buttonAddMeci;
        private ListBox listBox1;
        private Button buttonAfisEchipe;
        private Button button3;
        private TextBox textBoxCatareEhipa;
    }
}
