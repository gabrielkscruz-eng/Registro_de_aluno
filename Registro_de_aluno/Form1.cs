using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Registro_de_aluno
{
    // Gabriel Kevin Souza Cruz Ra: 241898
    public partial class Registro : Form
    {
        public Registro()
        {
            InitializeComponent();
        }
        #region Lixo
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void Registro_Load(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Dtg_alunos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }
        #endregion
        #region btn sair

        private void Registro_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(MessageBox.Show("Quer sair", "Saindo", MessageBoxButtons.YesNo, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button2)== DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        #endregion
        #region Btn cadastrar
        private void btn_cadastrar_Click(object sender, EventArgs e)
        {
            if (txt_n_diciplina.Text.Length > 0 &&
                txt_n_matricula.Text.Length>0 &&
                txt_n_serie.Text.Length>0 &&
                txt_nt_1bis.Text.Length>0 &&
                txt_nt_2bis.Text.Length > 0 &&
                txt_nt_3bis.Text.Length > 0 &&
                txt_nt_4bis.Text.Length > 0)
            {
                Dtg_alunos.Enabled = true;
                DataRow novalinha = DtsAlunos.Tables["Alunos"].NewRow();  
                novalinha["Nm_diciplina"] = txt_n_diciplina.Text.ToString();
                novalinha["Nu_matricula"] = txt_n_matricula.Text.ToString();
                novalinha["num_serie"] = txt_n_serie.Text.ToString();
                novalinha["nt_1bimestre"] = txt_nt_1bis.Text.ToString();
                novalinha["nt_2bimestre"] = txt_nt_2bis.Text.ToString();
                novalinha["nt_3bimestre"] = txt_nt_3bis.Text.ToString();
                novalinha["nt_4bimestre"] = txt_nt_4bis.Text.ToString();
                Double media = (Convert.ToDouble(txt_nt_1bis.Text) +
                    Convert.ToDouble(txt_nt_2bis.Text) +
                    Convert.ToDouble(txt_nt_3bis.Text) +
                    Convert.ToDouble(txt_nt_4bis.Text)) / 4;               
                novalinha["media"] = media;
                string status;
                if (media >= 6) { status = "Aprovado"; }
                else { status = "Reprovado"; }
                novalinha["status"] = status;
                DtsAlunos.Tables[0].Rows.Add(novalinha);
                txt_n_diciplina.Clear();
                txt_n_matricula.Clear();
                txt_n_serie.Clear();
                txt_nt_1bis.Clear();
                txt_nt_2bis.Clear();
                txt_nt_3bis.Clear();
                txt_nt_4bis.Clear();
            }
            else
            {
                MessageBox.Show("Preencha todos campos", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }
        #endregion
        #region Busca
        private void txt_busca_TextChanged(object sender, EventArgs e)
        {
            switch (cbx_filtro.Text)
            {
                case "Nome da disciplina":
                    Bsalunos.Filter = "Nm_diciplina like '%" + txt_busca.Text + "%'";
                    break;
                case "Série":
                    Bsalunos.Filter = "num_serie like '%" + txt_busca.Text + "%'";
                    break;
                case "N° de matrícula":
                    Bsalunos.Filter = "Nu_matricula like '%" + txt_busca.Text + "%'";
                    break;
                case "Nota 1° Bis":
                    Bsalunos.Filter = "nt_1bimestre like '%" + txt_busca.Text + "%'";
                    break;
                case "Nota 2° Bis":
                    Bsalunos.Filter = "nt_2bimestre like '%" + txt_busca.Text + "%'";
                    break;
                case "Nota 3° Bis":
                    Bsalunos.Filter = "nt_3bimestre like '%" + txt_busca.Text + "%'";
                    break;
                case "Nota 4° Bis":
                    Bsalunos.Filter = "nt_4bimestre like '%" + txt_busca.Text + "%'";
                    break;
                case "Média":
                    Bsalunos.Filter = "media like '%" + txt_busca.Text + "%'";
                    break;
                case "Status":
                    Bsalunos.Filter = "status like '%" + txt_busca.Text + "%'";
                    break;
                default:
                    txt_busca.Clear();
                    MessageBox.Show("Escolha um filtro", "Erro");
                    break;



            }
        }





        #endregion

        
        #region Por coluna
        private void porColunaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog.Filter = "Arquivo texto|*.txt";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                StreamWriter escritor = new StreamWriter(saveFileDialog.FileName);
                for (int i = 0; i < DtsAlunos.Tables["Alunos"].Rows.Count; i++)
                {
                    escritor.WriteLine(DtsAlunos.Tables["Alunos"].Rows[i]["Nm_diciplina"]);
                    escritor.WriteLine(DtsAlunos.Tables["Alunos"].Rows[i]["num_serie"]);
                    escritor.WriteLine(DtsAlunos.Tables["Alunos"].Rows[i]["Nu_matricula"]);
                    escritor.WriteLine(DtsAlunos.Tables["Alunos"].Rows[i]["nt_1bimestre"]);
                    escritor.WriteLine(DtsAlunos.Tables["Alunos"].Rows[i]["nt_2bimestre"]);
                    escritor.WriteLine(DtsAlunos.Tables["Alunos"].Rows[i]["nt_3bimestre"]);
                    escritor.WriteLine(DtsAlunos.Tables["Alunos"].Rows[i]["nt_4bimestre"]);
                    escritor.WriteLine(DtsAlunos.Tables["Alunos"].Rows[i]["media"]);
                    escritor.WriteLine(DtsAlunos.Tables["Alunos"].Rows[i]["status"]);
                    escritor.WriteLine(string.Empty);
                }
                escritor.Dispose();
            }
        }
        #endregion

        #region Por linha
        private void porLinhaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog.Filter = "Arquivo texto|*.txt";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                StreamWriter escritor = new StreamWriter(saveFileDialog.FileName);
                for (int i = 0; i < DtsAlunos.Tables["Alunos"].Rows.Count; i++)
                {
                    string Nm_diciplina = Dtg_alunos.Rows[i].Cells[0].Value.ToString();
                    string num_serie = Dtg_alunos.Rows[i].Cells[1].Value.ToString();
                    string Nu_matricula = Dtg_alunos.Rows[i].Cells[2].Value.ToString();
                    string nt_1bimestre = Dtg_alunos.Rows[i].Cells[3].Value.ToString();
                    string nt_2bimestre = Dtg_alunos.Rows[i].Cells[4].Value.ToString();
                    string nt_3bimestre = Dtg_alunos.Rows[i].Cells[5].Value.ToString();
                    string nt_4bimestre = Dtg_alunos.Rows[i].Cells[6].Value.ToString();
                    string media = Dtg_alunos.Rows[i].Cells[7].Value.ToString();
                    string status = Dtg_alunos.Rows[i].Cells[8].Value.ToString();
                    escritor.WriteLine(Nm_diciplina + "|" + num_serie + "|" +
                        nt_1bimestre + "|" + nt_2bimestre + "|" + nt_3bimestre + "|" +
                        nt_4bimestre + "|" + media + "|" + status);
                }
                escritor.Dispose();
            }
        }
        #endregion
    }
}
