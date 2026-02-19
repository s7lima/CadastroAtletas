namespace CadastroAtletas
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
            textBoxNome = new TextBox();
            textBoxNacionalidade = new TextBox();
            textBoxModalidade = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            comboBoxGenero = new ComboBox();
            label4 = new Label();
            dateTime = new DateTimePicker();
            label5 = new Label();
            comboBoxSangue = new ComboBox();
            label6 = new Label();
            maskedTextBoxPeso = new MaskedTextBox();
            label7 = new Label();
            maskedTextBoxAltura = new MaskedTextBox();
            label8 = new Label();
            textBoxObservacao = new TextBox();
            label9 = new Label();
            Cadastrar = new Button();
            label10 = new Label();
            label11 = new Label();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            dataGrid = new DataGridView();
            atualizar = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGrid).BeginInit();
            SuspendLayout();
            // 
            // textBoxNome
            // 
            textBoxNome.Location = new Point(30, 79);
            textBoxNome.Name = "textBoxNome";
            textBoxNome.Size = new Size(100, 23);
            textBoxNome.TabIndex = 0;
            textBoxNome.TextChanged += textBoxNome_TextChanged;
            // 
            // textBoxNacionalidade
            // 
            textBoxNacionalidade.Location = new Point(136, 79);
            textBoxNacionalidade.Name = "textBoxNacionalidade";
            textBoxNacionalidade.Size = new Size(100, 23);
            textBoxNacionalidade.TabIndex = 1;
            textBoxNacionalidade.TextChanged += textBoxNacionalidade_TextChanged;
            // 
            // textBoxModalidade
            // 
            textBoxModalidade.Location = new Point(242, 79);
            textBoxModalidade.Name = "textBoxModalidade";
            textBoxModalidade.Size = new Size(100, 23);
            textBoxModalidade.TabIndex = 2;
            textBoxModalidade.TextChanged += textBoxModalidade_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 61);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 3;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(136, 61);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 4;
            label2.Text = "Nacionalidade";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(242, 61);
            label3.Name = "label3";
            label3.Size = new Size(70, 15);
            label3.TabIndex = 5;
            label3.Text = "Modalidade";
            // 
            // comboBoxGenero
            // 
            comboBoxGenero.FormattingEnabled = true;
            comboBoxGenero.Location = new Point(348, 79);
            comboBoxGenero.Name = "comboBoxGenero";
            comboBoxGenero.Size = new Size(121, 23);
            comboBoxGenero.TabIndex = 6;
            comboBoxGenero.SelectedIndexChanged += comboBoxGenero_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(348, 61);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 7;
            label4.Text = "Gênero";
            // 
            // dateTime
            // 
            dateTime.Location = new Point(30, 153);
            dateTime.Name = "dateTime";
            dateTime.Size = new Size(200, 23);
            dateTime.TabIndex = 8;
            dateTime.ValueChanged += dateTime_ValueChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(30, 135);
            label5.Name = "label5";
            label5.Size = new Size(114, 15);
            label5.TabIndex = 9;
            label5.Text = "Data de Nascimento";
            // 
            // comboBoxSangue
            // 
            comboBoxSangue.FormattingEnabled = true;
            comboBoxSangue.Location = new Point(28, 255);
            comboBoxSangue.Name = "comboBoxSangue";
            comboBoxSangue.Size = new Size(121, 23);
            comboBoxSangue.TabIndex = 10;
            comboBoxSangue.SelectedIndexChanged += comboBoxSangue_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(28, 237);
            label6.Name = "label6";
            label6.Size = new Size(90, 15);
            label6.TabIndex = 11;
            label6.Text = "Tipo Sanguineo";
            // 
            // maskedTextBoxPeso
            // 
            maskedTextBoxPeso.Location = new Point(155, 255);
            maskedTextBoxPeso.Name = "maskedTextBoxPeso";
            maskedTextBoxPeso.Size = new Size(100, 23);
            maskedTextBoxPeso.TabIndex = 12;
            maskedTextBoxPeso.MaskInputRejected += maskedTextBoxPeso_MaskInputRejected;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(155, 237);
            label7.Name = "label7";
            label7.Size = new Size(32, 15);
            label7.TabIndex = 13;
            label7.Text = "Peso";
            // 
            // maskedTextBoxAltura
            // 
            maskedTextBoxAltura.Location = new Point(261, 255);
            maskedTextBoxAltura.Name = "maskedTextBoxAltura";
            maskedTextBoxAltura.Size = new Size(100, 23);
            maskedTextBoxAltura.TabIndex = 14;
            maskedTextBoxAltura.MaskInputRejected += maskedTextBoxAltura_MaskInputRejected;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(261, 237);
            label8.Name = "label8";
            label8.Size = new Size(39, 15);
            label8.TabIndex = 15;
            label8.Text = "Altura";
            // 
            // textBoxObservacao
            // 
            textBoxObservacao.Location = new Point(367, 255);
            textBoxObservacao.Name = "textBoxObservacao";
            textBoxObservacao.Size = new Size(100, 23);
            textBoxObservacao.TabIndex = 16;
            textBoxObservacao.TextChanged += textBoxObservacao_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(368, 237);
            label9.Name = "label9";
            label9.Size = new Size(69, 15);
            label9.TabIndex = 17;
            label9.Text = "Observação";
            // 
            // Cadastrar
            // 
            Cadastrar.Location = new Point(28, 314);
            Cadastrar.Name = "Cadastrar";
            Cadastrar.Size = new Size(75, 23);
            Cadastrar.TabIndex = 18;
            Cadastrar.Text = "Cadastrar";
            Cadastrar.UseVisualStyleBackColor = true;
            Cadastrar.Click += Cadastrar_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(28, 26);
            label10.Name = "label10";
            label10.Size = new Size(87, 15);
            label10.TabIndex = 19;
            label10.Text = "Dados Pessoais";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(28, 210);
            label11.Name = "label11";
            label11.Size = new Size(88, 15);
            label11.TabIndex = 20;
            label11.Text = "Dados Medicos";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(1, 1);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(519, 933);
            tabControl1.TabIndex = 21;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(label10);
            tabPage1.Controls.Add(label11);
            tabPage1.Controls.Add(textBoxNome);
            tabPage1.Controls.Add(textBoxNacionalidade);
            tabPage1.Controls.Add(Cadastrar);
            tabPage1.Controls.Add(textBoxModalidade);
            tabPage1.Controls.Add(label9);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(textBoxObservacao);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label8);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(maskedTextBoxAltura);
            tabPage1.Controls.Add(comboBoxGenero);
            tabPage1.Controls.Add(label7);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(maskedTextBoxPeso);
            tabPage1.Controls.Add(dateTime);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(comboBoxSangue);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(511, 905);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dataGrid);
            tabPage2.Controls.Add(atualizar);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(511, 905);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dataGrid
            // 
            dataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGrid.Location = new Point(7, 16);
            dataGrid.Name = "dataGrid";
            dataGrid.Size = new Size(498, 525);
            dataGrid.TabIndex = 2;
            // 
            // atualizar
            // 
            atualizar.Location = new Point(206, 564);
            atualizar.Name = "atualizar";
            atualizar.Size = new Size(75, 23);
            atualizar.TabIndex = 0;
            atualizar.Text = "atualizar";
            atualizar.UseVisualStyleBackColor = true;
            atualizar.Click += atualizar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 728);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBoxNome;
        private TextBox textBoxNacionalidade;
        private TextBox textBoxModalidade;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox comboBoxGenero;
        private Label label4;
        private DateTimePicker dateTime;
        private Label label5;
        private ComboBox comboBoxSangue;
        private Label label6;
        private MaskedTextBox maskedTextBoxPeso;
        private Label label7;
        private MaskedTextBox maskedTextBoxAltura;
        private Label label8;
        private TextBox textBoxObservacao;
        private Label label9;
        private Button Cadastrar;
        private Label label10;
        private Label label11;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Button atualizar;
        private DataGridView dataGrid;
    }
}
