

namespace CadastroAtletas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //gênero
            comboBoxGenero.Items.Add("M");
            comboBoxGenero.Items.Add("F");
            //tipo sanguíneo
            comboBoxSangue.Items.Add("A-");
            comboBoxSangue.Items.Add("A+");
            comboBoxSangue.Items.Add("B-");
            comboBoxSangue.Items.Add("B+");
            comboBoxSangue.Items.Add("AB-");
            comboBoxSangue.Items.Add("AB+");
            comboBoxSangue.Items.Add("O+");
            comboBoxSangue.Items.Add("O-");
        }

        private double CalculaImc(Atleta atleta)
        {
            return (atleta.InformacoesMedicas.Peso / (atleta.InformacoesMedicas.Altura * atleta.InformacoesMedicas.Altura));
        }

        private void Cadastrar_Click(object sender, EventArgs e)
        {
            Atleta atleta = new Atleta();
            atleta.Nome = textBoxNome.Text;
            atleta.Nacionalidade = textBoxNacionalidade.Text;
            atleta.Modalidade = textBoxModalidade.Text;
            atleta.Genero = comboBoxGenero.SelectedItem.ToString();
            atleta.DataNascimento = dateTime.Value.Date;
            atleta.Idade = DateTime.Now.Year - atleta.DataNascimento.Year;
            atleta.InformacoesMedicas.Altura = Convert.ToDouble(maskedTextBoxAltura.Text);
            atleta.InformacoesMedicas.Peso = Convert.ToDouble(maskedTextBoxPeso.Text);
            atleta.InformacoesMedicas.TipoSanguineo = comboBoxSangue.SelectedItem.ToString();
            atleta.InformacoesMedicas.Alergia = textBoxObservacao.Text;
            atleta.InformacoesMedicas.IMC = CalculaImc(atleta);

            BancoDeDados.InserirAtleta(atleta);

            bool sucesso = BancoDeDados.InserirAtleta(atleta);

            if (sucesso)
                MessageBox.Show("Atleta cadastrado com sucesso!");
            else
                MessageBox.Show("Erro ao cadastrar atleta. Verifique o banco de dados.");
        }

        private void textBoxNome_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxNacionalidade_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxModalidade_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxGenero_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dateTime_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxSangue_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void maskedTextBoxPeso_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void maskedTextBoxAltura_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void textBoxObservacao_TextChanged(object sender, EventArgs e)
        {

        }

        private void atualizar_Click(object sender, EventArgs e)
        {
            dataGrid.DataSource = BancoDeDados.BuscaAtletas();
            dataGrid.Update();
        }
    }
}
