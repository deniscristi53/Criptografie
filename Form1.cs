
using System;
using System.IO;
using System.Drawing;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace criptografie
{
    public partial class Form1 : Form
    {
        TextBox txtInput, txtOutput, txtKey, txtIV;
        ComboBox cmbAlgorithm, cmbMode, cmbPadding;

        public Form1()
        {
            InitializeComponent();
            Controls.Clear();
            InitializeInterface();
        }

        private void InitializeInterface()
        {
            Text = "Criptare si Decriptare Fisiere";
            Size = new Size(900, 650);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;

            Label title = new Label
            {
                Text = "CRIPTARE SI DECRIPTARE FISIERE",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(230, 20)
            };
            Controls.Add(title);

            AddLabel("Input File:", 35, 90);
            txtInput = AddTextBox(145, 85, 550);
            AddButton("Browse", 710, 83, BrowseInput);

            AddLabel("Output File:", 35, 145);
            txtOutput = AddTextBox(145, 140, 550);
            AddButton("Browse", 710, 138, BrowseOutput);

            AddLabel("Algorithm:", 35, 210);
            cmbAlgorithm = AddComboBox(145, 205, 250,
                "DES", "TripleDES", "AES", "Rijndael", "RC2");

            AddLabel("Key:", 445, 210);
            txtKey = AddTextBox(500, 205, 340);

            AddLabel("Mode:", 35, 275);
            cmbMode = AddComboBox(145, 270, 250,
                "ECB", "CBC", "OFB", "CFB", "CTS");

            AddLabel("IV:", 445, 275);
            txtIV = AddTextBox(500, 270, 340);

            AddLabel("Padding:", 35, 340);
            cmbPadding = AddComboBox(145, 335, 300,
                "None", "PKCS7", "Zeros", "ANSIX923", "ISO10126");

            AddButton("Genereaza Key si IV", 500, 333,
                GenerateKeyAndIV, 180);

            AddButton("ENCRYPT", 190, 420, EncryptFile, 200);
            AddButton("DECRYPT", 490, 420, DecryptFile, 200);

            Label info = new Label
            {
                Text = "Selecteaza fisierele, algoritmul si parametrii de criptare.",
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Location = new Point(190, 510),
                ForeColor = Color.DarkSlateGray
            };
            Controls.Add(info);

            cmbAlgorithm.SelectedIndex = 2;
            cmbMode.SelectedIndex = 1;
            cmbPadding.SelectedIndex = 1;

            GenerateKeyAndIV(null, EventArgs.Empty);
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            });
        }

        private TextBox AddTextBox(int x, int y, int width)
        {
            TextBox txt = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 28),
                Font = new Font("Consolas", 9)
            };
            Controls.Add(txt);
            return txt;
        }

        private ComboBox AddComboBox(int x, int y, int width,
            params string[] items)
        {
            ComboBox cmb = new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            cmb.Items.AddRange(items);
            Controls.Add(cmb);
            return cmb;
        }

        private void AddButton(string text, int x, int y,
            EventHandler action, int width = 130)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(25, 75, 140),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btn.Click += action;
            Controls.Add(btn);
        }

        private void BrowseInput(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog();

            if (dialog.ShowDialog() == DialogResult.OK)
                txtInput.Text = dialog.FileName;
        }

        private void BrowseOutput(object sender, EventArgs e)
        {
            using SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "Toate fisierele (*.*)|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
                txtOutput.Text = dialog.FileName;
        }

        private SymmetricAlgorithm CreateAlgorithm()
        {
            switch (cmbAlgorithm.SelectedItem.ToString())
            {
                case "DES":
                    return DES.Create();

                case "TripleDES":
                    return TripleDES.Create();

                case "AES":
                    return Aes.Create();

                case "Rijndael":
                    return Rijndael.Create();

                case "RC2":
                    return RC2.Create();

                default:
                    throw new Exception("Algoritm necunoscut!");
            }
        }

        private void GenerateKeyAndIV(object sender, EventArgs e)
        {
            try
            {
                using SymmetricAlgorithm algorithm = CreateAlgorithm();

                algorithm.GenerateKey();
                algorithm.GenerateIV();

                txtKey.Text = Convert.ToHexString(algorithm.Key);
                txtIV.Text = Convert.ToHexString(algorithm.IV);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Eroare");
            }
        }

        private byte[] HexToBytes(string value)
        {
            return Convert.FromHexString(
                value.Replace(" ", "").Trim());
        }

        private void ProcessFile(bool encrypt)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtInput.Text) ||
                    string.IsNullOrWhiteSpace(txtOutput.Text))
                {
                    MessageBox.Show("Selecteaza fisierele de intrare si iesire!");
                    return;
                }

                if (!File.Exists(txtInput.Text))
                {
                    MessageBox.Show("Fisierul de intrare nu exista!");
                    return;
                }

                if (string.Equals(
                    Path.GetFullPath(txtInput.Text),
                    Path.GetFullPath(txtOutput.Text),
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Fisierul de iesire trebuie sa fie diferit!");
                    return;
                }

                byte[] key = HexToBytes(txtKey.Text);
                byte[] iv = HexToBytes(txtIV.Text);

                using SymmetricAlgorithm algorithm = CreateAlgorithm();

                if (!algorithm.ValidKeySize(key.Length * 8))
                    throw new Exception("Lungimea cheii nu este valida!");

                algorithm.Key = key;

                string selectedMode = cmbMode.SelectedItem.ToString();

                algorithm.Mode = (CipherMode)Enum.Parse(
                    typeof(CipherMode), selectedMode);

                string selectedPadding = cmbPadding.SelectedItem.ToString();

                algorithm.Padding = selectedPadding switch
                {
                    "None" => PaddingMode.None,
                    "PKCS7" => PaddingMode.PKCS7,
                    "Zeros" => PaddingMode.Zeros,
                    "ANSIX923" => PaddingMode.ANSIX923,
                    "ISO10126" => PaddingMode.ISO10126,
                    _ => PaddingMode.PKCS7
                };

                if (selectedMode != "ECB")
                {
                    if (iv.Length != algorithm.BlockSize / 8)
                        throw new Exception("Lungimea IV nu este valida!");

                    algorithm.IV = iv;
                }

                if (selectedMode == "CFB" || selectedMode == "OFB")
                    algorithm.FeedbackSize = 8;

                using ICryptoTransform transform = encrypt
                    ? algorithm.CreateEncryptor()
                    : algorithm.CreateDecryptor();

                byte[] input = File.ReadAllBytes(txtInput.Text);

                byte[] output = transform.TransformFinalBlock(
                    input, 0, input.Length);

                File.WriteAllBytes(txtOutput.Text, output);

                MessageBox.Show(
                    encrypt
                    ? "Fisier criptat cu succes!"
                    : "Fisier decriptat cu succes!",
                    "Succes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Operatia nu a putut fi efectuata:\n" + ex.Message,
                    "Eroare",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void EncryptFile(object sender, EventArgs e)
        {
            ProcessFile(true);
        }

        private void DecryptFile(object sender, EventArgs e)
        {
            ProcessFile(false);
        }

        // Pastram metodele existente in Designer.
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
