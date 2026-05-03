using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaNotas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lblAMediaAlunos_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Verifica se algum campo de nota está vazio ou contém apenas espaços
            if (
                string.IsNullOrWhiteSpace(txtAlu1Nota1.Text) || 
                string.IsNullOrWhiteSpace(txtAlu1Nota2.Text) ||
                string.IsNullOrWhiteSpace(txtAlu1Nota3.Text) ||
                string.IsNullOrWhiteSpace(txtAlu1Nota4.Text) ||

                string.IsNullOrWhiteSpace(txtAlu2Nota1.Text) ||
                string.IsNullOrWhiteSpace(txtAlu2Nota2.Text) ||
                string.IsNullOrWhiteSpace(txtAlu2Nota3.Text) ||
                string.IsNullOrWhiteSpace(txtAlu2Nota4.Text) ||

                string.IsNullOrWhiteSpace(txtAlu3Nota1.Text) ||
                string.IsNullOrWhiteSpace(txtAlu3Nota2.Text) ||
                string.IsNullOrWhiteSpace(txtAlu3Nota3.Text) ||
                string.IsNullOrWhiteSpace(txtAlu3Nota4.Text) ||

                string.IsNullOrWhiteSpace(txtAlu4Nota1.Text) ||
                string.IsNullOrWhiteSpace(txtAlu4Nota2.Text) ||
                string.IsNullOrWhiteSpace(txtAlu4Nota3.Text) ||
                string.IsNullOrWhiteSpace(txtAlu4Nota4.Text)
            )
            {
                // Exibe aviso e interrompe a execução se houver campos vazios
                MessageBox.Show("Preencha todas as notas!");
                return;
            }


                // matriz 4x4: 4 alunos x 4 notas
                double[,] notas =
            {
                { Convert.ToDouble(txtAlu1Nota1.Text), Convert.ToDouble(txtAlu1Nota2.Text), Convert.ToDouble(txtAlu1Nota3.Text), Convert.ToDouble(txtAlu1Nota4.Text) },
                { Convert.ToDouble(txtAlu2Nota1.Text), Convert.ToDouble(txtAlu2Nota2.Text), Convert.ToDouble(txtAlu2Nota3.Text), Convert.ToDouble(txtAlu2Nota4.Text) },
                { Convert.ToDouble(txtAlu3Nota1.Text), Convert.ToDouble(txtAlu3Nota2.Text), Convert.ToDouble(txtAlu3Nota3.Text), Convert.ToDouble(txtAlu3Nota4.Text) },
                { Convert.ToDouble(txtAlu4Nota1.Text), Convert.ToDouble(txtAlu4Nota2.Text), Convert.ToDouble(txtAlu4Nota3.Text), Convert.ToDouble(txtAlu4Nota4.Text) }
            };

                lstResultados.Items.Clear();

                // Calcular a média de cada aluno
                string[] alunos = { "Aluno 1", "Aluno 2", "Aluno 3", "Aluno 4" };
                double MaiorMedia = 0;
                int AlunoMelhor = 0;

                for (int i = 0; i < 4; i++)
                {
                    double SomaAluno = 0;
                    for (int j = 0; j < 4; j++)
                    {
                        SomaAluno += notas[i, j];
                    }
                    double MediaAluno = SomaAluno / 4;

                    if (MediaAluno > MaiorMedia)
                    {
                        MaiorMedia = MediaAluno;
                        AlunoMelhor = i;
                    }

                    lstResultados.Items.Add($"{alunos[i]}; {MediaAluno:F2}");

                    lblResultados.Text = $"Melhor Aluno: {alunos[AlunoMelhor]} ({MaiorMedia:F2})\n" +
                       $"Consulte as notas na lista ao lado.";
                }
            }
        }
    }