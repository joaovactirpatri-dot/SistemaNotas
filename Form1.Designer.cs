namespace SistemaNotas
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblAluno1 = new System.Windows.Forms.Label();
            this.lblAluno2 = new System.Windows.Forms.Label();
            this.lblAluno3 = new System.Windows.Forms.Label();
            this.lblAluno4 = new System.Windows.Forms.Label();
            this.lblNota1 = new System.Windows.Forms.Label();
            this.lblNota2 = new System.Windows.Forms.Label();
            this.lblNota3 = new System.Windows.Forms.Label();
            this.lblNota4 = new System.Windows.Forms.Label();
            this.grpEntradaNotas = new System.Windows.Forms.GroupBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.lblMediaFinal = new System.Windows.Forms.Label();
            this.lblAMediaAlunos = new System.Windows.Forms.Label();
            this.lblResultados = new System.Windows.Forms.Label();
            this.lstResultados = new System.Windows.Forms.ListView();
            this.txtAlu1Nota1 = new System.Windows.Forms.TextBox();
            this.txtAlu2Nota1 = new System.Windows.Forms.TextBox();
            this.txtAlu3Nota1 = new System.Windows.Forms.TextBox();
            this.txtAlu4Nota1 = new System.Windows.Forms.TextBox();
            this.txtAlu1Nota2 = new System.Windows.Forms.TextBox();
            this.txtAlu2Nota2 = new System.Windows.Forms.TextBox();
            this.txtAlu3Nota2 = new System.Windows.Forms.TextBox();
            this.txtAlu4Nota2 = new System.Windows.Forms.TextBox();
            this.txtAlu1Nota3 = new System.Windows.Forms.TextBox();
            this.txtAlu2Nota3 = new System.Windows.Forms.TextBox();
            this.txtAlu3Nota3 = new System.Windows.Forms.TextBox();
            this.txtAlu4Nota3 = new System.Windows.Forms.TextBox();
            this.txtAlu1Nota4 = new System.Windows.Forms.TextBox();
            this.txtAlu2Nota4 = new System.Windows.Forms.TextBox();
            this.txtAlu3Nota4 = new System.Windows.Forms.TextBox();
            this.txtAlu4Nota4 = new System.Windows.Forms.TextBox();
            this.grpEntradaNotas.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblAluno1
            // 
            this.lblAluno1.AutoSize = true;
            this.lblAluno1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAluno1.Location = new System.Drawing.Point(6, 61);
            this.lblAluno1.Name = "lblAluno1";
            this.lblAluno1.Size = new System.Drawing.Size(63, 20);
            this.lblAluno1.TabIndex = 0;
            this.lblAluno1.Text = "Aluno 1";
            // 
            // lblAluno2
            // 
            this.lblAluno2.AutoSize = true;
            this.lblAluno2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblAluno2.Location = new System.Drawing.Point(6, 99);
            this.lblAluno2.Name = "lblAluno2";
            this.lblAluno2.Size = new System.Drawing.Size(63, 20);
            this.lblAluno2.TabIndex = 1;
            this.lblAluno2.Text = "Aluno 2";
            // 
            // lblAluno3
            // 
            this.lblAluno3.AutoSize = true;
            this.lblAluno3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblAluno3.Location = new System.Drawing.Point(6, 134);
            this.lblAluno3.Name = "lblAluno3";
            this.lblAluno3.Size = new System.Drawing.Size(63, 20);
            this.lblAluno3.TabIndex = 2;
            this.lblAluno3.Text = "Aluno 3";
            // 
            // lblAluno4
            // 
            this.lblAluno4.AutoSize = true;
            this.lblAluno4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblAluno4.Location = new System.Drawing.Point(6, 169);
            this.lblAluno4.Name = "lblAluno4";
            this.lblAluno4.Size = new System.Drawing.Size(63, 20);
            this.lblAluno4.TabIndex = 3;
            this.lblAluno4.Text = "Aluno 4";
            // 
            // lblNota1
            // 
            this.lblNota1.AutoSize = true;
            this.lblNota1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNota1.Location = new System.Drawing.Point(83, 29);
            this.lblNota1.Name = "lblNota1";
            this.lblNota1.Size = new System.Drawing.Size(56, 20);
            this.lblNota1.TabIndex = 4;
            this.lblNota1.Text = "Nota 1";
            // 
            // lblNota2
            // 
            this.lblNota2.AutoSize = true;
            this.lblNota2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNota2.Location = new System.Drawing.Point(162, 29);
            this.lblNota2.Name = "lblNota2";
            this.lblNota2.Size = new System.Drawing.Size(56, 20);
            this.lblNota2.TabIndex = 5;
            this.lblNota2.Text = "Nota 2";
            // 
            // lblNota3
            // 
            this.lblNota3.AutoSize = true;
            this.lblNota3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNota3.Location = new System.Drawing.Point(244, 29);
            this.lblNota3.Name = "lblNota3";
            this.lblNota3.Size = new System.Drawing.Size(56, 20);
            this.lblNota3.TabIndex = 6;
            this.lblNota3.Text = "Nota 3";
            // 
            // lblNota4
            // 
            this.lblNota4.AutoSize = true;
            this.lblNota4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNota4.Location = new System.Drawing.Point(325, 29);
            this.lblNota4.Name = "lblNota4";
            this.lblNota4.Size = new System.Drawing.Size(56, 20);
            this.lblNota4.TabIndex = 7;
            this.lblNota4.Text = "Nota 4";
            // 
            // grpEntradaNotas
            // 
            this.grpEntradaNotas.Controls.Add(this.txtAlu4Nota4);
            this.grpEntradaNotas.Controls.Add(this.txtAlu3Nota4);
            this.grpEntradaNotas.Controls.Add(this.txtAlu2Nota4);
            this.grpEntradaNotas.Controls.Add(this.txtAlu1Nota4);
            this.grpEntradaNotas.Controls.Add(this.txtAlu4Nota3);
            this.grpEntradaNotas.Controls.Add(this.txtAlu3Nota3);
            this.grpEntradaNotas.Controls.Add(this.txtAlu2Nota3);
            this.grpEntradaNotas.Controls.Add(this.txtAlu1Nota3);
            this.grpEntradaNotas.Controls.Add(this.txtAlu4Nota2);
            this.grpEntradaNotas.Controls.Add(this.txtAlu3Nota2);
            this.grpEntradaNotas.Controls.Add(this.txtAlu2Nota2);
            this.grpEntradaNotas.Controls.Add(this.txtAlu1Nota2);
            this.grpEntradaNotas.Controls.Add(this.txtAlu4Nota1);
            this.grpEntradaNotas.Controls.Add(this.txtAlu3Nota1);
            this.grpEntradaNotas.Controls.Add(this.txtAlu2Nota1);
            this.grpEntradaNotas.Controls.Add(this.txtAlu1Nota1);
            this.grpEntradaNotas.Controls.Add(this.lblAluno4);
            this.grpEntradaNotas.Controls.Add(this.lblNota1);
            this.grpEntradaNotas.Controls.Add(this.lblAluno3);
            this.grpEntradaNotas.Controls.Add(this.lblNota2);
            this.grpEntradaNotas.Controls.Add(this.lblAluno2);
            this.grpEntradaNotas.Controls.Add(this.lblNota3);
            this.grpEntradaNotas.Controls.Add(this.lblAluno1);
            this.grpEntradaNotas.Controls.Add(this.lblNota4);
            this.grpEntradaNotas.Location = new System.Drawing.Point(12, 47);
            this.grpEntradaNotas.Name = "grpEntradaNotas";
            this.grpEntradaNotas.Size = new System.Drawing.Size(445, 231);
            this.grpEntradaNotas.TabIndex = 8;
            this.grpEntradaNotas.TabStop = false;
            this.grpEntradaNotas.Text = "Entrada de Notas (4x4): 4 alunos, 4 notas cada";
            this.grpEntradaNotas.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // btnCalcular
            // 
            this.btnCalcular.BackColor = System.Drawing.Color.SteelBlue;
            this.btnCalcular.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcular.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnCalcular.Location = new System.Drawing.Point(491, 60);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(245, 90);
            this.btnCalcular.TabIndex = 9;
            this.btnCalcular.Text = "CALCULAR";
            this.btnCalcular.UseVisualStyleBackColor = false;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // lblMediaFinal
            // 
            this.lblMediaFinal.AutoSize = true;
            this.lblMediaFinal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblMediaFinal.Location = new System.Drawing.Point(488, 180);
            this.lblMediaFinal.Name = "lblMediaFinal";
            this.lblMediaFinal.Size = new System.Drawing.Size(203, 17);
            this.lblMediaFinal.TabIndex = 10;
            this.lblMediaFinal.Text = "Medias Finais e Destaques";
            // 
            // lblAMediaAlunos
            // 
            this.lblAMediaAlunos.AutoSize = true;
            this.lblAMediaAlunos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblAMediaAlunos.Location = new System.Drawing.Point(488, 200);
            this.lblAMediaAlunos.Name = "lblAMediaAlunos";
            this.lblAMediaAlunos.Size = new System.Drawing.Size(124, 17);
            this.lblAMediaAlunos.TabIndex = 11;
            this.lblAMediaAlunos.Text = "Média dos Alunos:";
            this.lblAMediaAlunos.Click += new System.EventHandler(this.lblAMediaAlunos_Click);
            // 
            // lblResultados
            // 
            this.lblResultados.AutoSize = true;
            this.lblResultados.BackColor = System.Drawing.Color.SteelBlue;
            this.lblResultados.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.lblResultados.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblResultados.Location = new System.Drawing.Point(487, 357);
            this.lblResultados.Name = "lblResultados";
            this.lblResultados.Size = new System.Drawing.Size(119, 24);
            this.lblResultados.TabIndex = 12;
            this.lblResultados.Text = "Maior Média:";
            // 
            // lstResultados
            // 
            this.lstResultados.HideSelection = false;
            this.lstResultados.Location = new System.Drawing.Point(491, 220);
            this.lstResultados.Name = "lstResultados";
            this.lstResultados.Size = new System.Drawing.Size(245, 112);
            this.lstResultados.TabIndex = 13;
            this.lstResultados.UseCompatibleStateImageBehavior = false;
            // 
            // txtAlu1Nota1
            // 
            this.txtAlu1Nota1.Location = new System.Drawing.Point(87, 60);
            this.txtAlu1Nota1.Name = "txtAlu1Nota1";
            this.txtAlu1Nota1.Size = new System.Drawing.Size(52, 20);
            this.txtAlu1Nota1.TabIndex = 8;
            // 
            // txtAlu2Nota1
            // 
            this.txtAlu2Nota1.Location = new System.Drawing.Point(87, 99);
            this.txtAlu2Nota1.Name = "txtAlu2Nota1";
            this.txtAlu2Nota1.Size = new System.Drawing.Size(52, 20);
            this.txtAlu2Nota1.TabIndex = 9;
            // 
            // txtAlu3Nota1
            // 
            this.txtAlu3Nota1.Location = new System.Drawing.Point(87, 133);
            this.txtAlu3Nota1.Name = "txtAlu3Nota1";
            this.txtAlu3Nota1.Size = new System.Drawing.Size(52, 20);
            this.txtAlu3Nota1.TabIndex = 10;
            // 
            // txtAlu4Nota1
            // 
            this.txtAlu4Nota1.Location = new System.Drawing.Point(87, 169);
            this.txtAlu4Nota1.Name = "txtAlu4Nota1";
            this.txtAlu4Nota1.Size = new System.Drawing.Size(52, 20);
            this.txtAlu4Nota1.TabIndex = 11;
            // 
            // txtAlu1Nota2
            // 
            this.txtAlu1Nota2.Location = new System.Drawing.Point(166, 60);
            this.txtAlu1Nota2.Name = "txtAlu1Nota2";
            this.txtAlu1Nota2.Size = new System.Drawing.Size(52, 20);
            this.txtAlu1Nota2.TabIndex = 12;
            // 
            // txtAlu2Nota2
            // 
            this.txtAlu2Nota2.Location = new System.Drawing.Point(166, 99);
            this.txtAlu2Nota2.Name = "txtAlu2Nota2";
            this.txtAlu2Nota2.Size = new System.Drawing.Size(52, 20);
            this.txtAlu2Nota2.TabIndex = 13;
            // 
            // txtAlu3Nota2
            // 
            this.txtAlu3Nota2.Location = new System.Drawing.Point(166, 136);
            this.txtAlu3Nota2.Name = "txtAlu3Nota2";
            this.txtAlu3Nota2.Size = new System.Drawing.Size(52, 20);
            this.txtAlu3Nota2.TabIndex = 14;
            // 
            // txtAlu4Nota2
            // 
            this.txtAlu4Nota2.Location = new System.Drawing.Point(166, 171);
            this.txtAlu4Nota2.Name = "txtAlu4Nota2";
            this.txtAlu4Nota2.Size = new System.Drawing.Size(52, 20);
            this.txtAlu4Nota2.TabIndex = 15;
            // 
            // txtAlu1Nota3
            // 
            this.txtAlu1Nota3.Location = new System.Drawing.Point(248, 60);
            this.txtAlu1Nota3.Name = "txtAlu1Nota3";
            this.txtAlu1Nota3.Size = new System.Drawing.Size(52, 20);
            this.txtAlu1Nota3.TabIndex = 16;
            // 
            // txtAlu2Nota3
            // 
            this.txtAlu2Nota3.Location = new System.Drawing.Point(248, 101);
            this.txtAlu2Nota3.Name = "txtAlu2Nota3";
            this.txtAlu2Nota3.Size = new System.Drawing.Size(52, 20);
            this.txtAlu2Nota3.TabIndex = 17;
            // 
            // txtAlu3Nota3
            // 
            this.txtAlu3Nota3.Location = new System.Drawing.Point(248, 136);
            this.txtAlu3Nota3.Name = "txtAlu3Nota3";
            this.txtAlu3Nota3.Size = new System.Drawing.Size(52, 20);
            this.txtAlu3Nota3.TabIndex = 18;
            // 
            // txtAlu4Nota3
            // 
            this.txtAlu4Nota3.Location = new System.Drawing.Point(248, 173);
            this.txtAlu4Nota3.Name = "txtAlu4Nota3";
            this.txtAlu4Nota3.Size = new System.Drawing.Size(52, 20);
            this.txtAlu4Nota3.TabIndex = 19;
            // 
            // txtAlu1Nota4
            // 
            this.txtAlu1Nota4.Location = new System.Drawing.Point(329, 63);
            this.txtAlu1Nota4.Name = "txtAlu1Nota4";
            this.txtAlu1Nota4.Size = new System.Drawing.Size(52, 20);
            this.txtAlu1Nota4.TabIndex = 20;
            // 
            // txtAlu2Nota4
            // 
            this.txtAlu2Nota4.Location = new System.Drawing.Point(329, 101);
            this.txtAlu2Nota4.Name = "txtAlu2Nota4";
            this.txtAlu2Nota4.Size = new System.Drawing.Size(52, 20);
            this.txtAlu2Nota4.TabIndex = 21;
            // 
            // txtAlu3Nota4
            // 
            this.txtAlu3Nota4.Location = new System.Drawing.Point(329, 136);
            this.txtAlu3Nota4.Name = "txtAlu3Nota4";
            this.txtAlu3Nota4.Size = new System.Drawing.Size(52, 20);
            this.txtAlu3Nota4.TabIndex = 22;
            // 
            // txtAlu4Nota4
            // 
            this.txtAlu4Nota4.Location = new System.Drawing.Point(329, 173);
            this.txtAlu4Nota4.Name = "txtAlu4Nota4";
            this.txtAlu4Nota4.Size = new System.Drawing.Size(52, 20);
            this.txtAlu4Nota4.TabIndex = 23;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lstResultados);
            this.Controls.Add(this.lblResultados);
            this.Controls.Add(this.lblAMediaAlunos);
            this.Controls.Add(this.lblMediaFinal);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.grpEntradaNotas);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpEntradaNotas.ResumeLayout(false);
            this.grpEntradaNotas.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAluno1;
        private System.Windows.Forms.Label lblAluno2;
        private System.Windows.Forms.Label lblAluno3;
        private System.Windows.Forms.Label lblAluno4;
        private System.Windows.Forms.Label lblNota1;
        private System.Windows.Forms.Label lblNota2;
        private System.Windows.Forms.Label lblNota3;
        private System.Windows.Forms.Label lblNota4;
        private System.Windows.Forms.GroupBox grpEntradaNotas;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Label lblMediaFinal;
        private System.Windows.Forms.Label lblAMediaAlunos;
        private System.Windows.Forms.Label lblResultados;
        private System.Windows.Forms.ListView lstResultados;
        private System.Windows.Forms.TextBox txtAlu4Nota4;
        private System.Windows.Forms.TextBox txtAlu3Nota4;
        private System.Windows.Forms.TextBox txtAlu2Nota4;
        private System.Windows.Forms.TextBox txtAlu1Nota4;
        private System.Windows.Forms.TextBox txtAlu4Nota3;
        private System.Windows.Forms.TextBox txtAlu3Nota3;
        private System.Windows.Forms.TextBox txtAlu2Nota3;
        private System.Windows.Forms.TextBox txtAlu1Nota3;
        private System.Windows.Forms.TextBox txtAlu4Nota2;
        private System.Windows.Forms.TextBox txtAlu3Nota2;
        private System.Windows.Forms.TextBox txtAlu2Nota2;
        private System.Windows.Forms.TextBox txtAlu1Nota2;
        private System.Windows.Forms.TextBox txtAlu4Nota1;
        private System.Windows.Forms.TextBox txtAlu3Nota1;
        private System.Windows.Forms.TextBox txtAlu2Nota1;
        private System.Windows.Forms.TextBox txtAlu1Nota1;
    }
}

