using System.Security.Cryptography;
using System.Text;

namespace OneTimePadCryptanalysis
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OneTimePadCipher();
        }

        void OneTimePadCipher()
        {
            string text = textBox1.Text;
            string key = textBox2.Text;

            int mode = 0;

            if (checkBox1.Checked == true)
            {
                mode++;
            }

            if (checkBox2.Checked == true)
            {
                mode++;
            }

            if (checkBox3.Checked == true)
            {
                mode++;
            }

            if (mode != 1)
            {
                MessageBox.Show("Виберіть лише один режим роботи.");
                return;
            }

            if (text.Length == 0 && checkBox3.Checked == false)
            {
                MessageBox.Show("Введіть текст.");
                return;
            }

            try
            {
                if (checkBox1.Checked == true)
                {
                    byte[] textBytes = Encoding.UTF8.GetBytes(text);
                    byte[] keyBytes = new byte[textBytes.Length];
                    byte[] result = new byte[textBytes.Length];

                    using (var random = RandomNumberGenerator.Create())
                    {
                        random.GetBytes(keyBytes);
                    }

                    for (int i = 0; i < textBytes.Length; i++)
                    {
                        result[i] = (byte)(textBytes[i] ^ keyBytes[i]);
                    }

                    textBox2.Text = Convert.ToBase64String(keyBytes);

                    label3.Text = Convert.ToBase64String(result);
                }

                else if (checkBox2.Checked == true)
                {
                    if (string.IsNullOrWhiteSpace(key))
                    {
                        MessageBox.Show("Введіть ключ шифрування.");
                        return;
                    }

                    byte[] textBytes = Convert.FromBase64String(text);
                    byte[] keyBytes = Convert.FromBase64String(key);
                    byte[] result = new byte[textBytes.Length];

                    if (textBytes.Length != keyBytes.Length)
                    {
                        MessageBox.Show("Неправильна довжина ключа.");
                        return;
                    }

                    for (int i = 0; i < textBytes.Length; i++)
                    {
                        result[i] = (byte)(textBytes[i] ^ keyBytes[i]);
                    }

                    label3.Text = Encoding.UTF8.GetString(result);
                }

                else if (checkBox3.Checked == true)
                {
                    Cryptanalysis();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        void Cryptanalysis()
        {
            string firstText = "HELLO";
            string secondText = "WORLD";

            byte[] first = Encoding.UTF8.GetBytes(firstText);
            byte[] second = Encoding.UTF8.GetBytes(secondText);

            byte[] key = new byte[first.Length];

            byte[] firstEncrypted = new byte[first.Length];
            byte[] secondEncrypted = new byte[second.Length];

            byte[] result = new byte[first.Length];

            using (var random = RandomNumberGenerator.Create())
            {
                random.GetBytes(key);
            }

            for (int i = 0; i < first.Length; i++)
            {
                firstEncrypted[i] = (byte)(first[i] ^ key[i]);

                secondEncrypted[i] = (byte)(second[i] ^ key[i]);
            }

            for (int i = 0; i < first.Length; i++)
            {
                result[i] = (byte)(firstEncrypted[i]
                                  ^ secondEncrypted[i]
                                  ^ first[i]);
            }

            label3.Text =
                "Перше повідомлення: " + firstText + "\n" +
                "Перший шифротекст: " +
                Convert.ToBase64String(firstEncrypted) + "\n" +
                "Другий шифротекст: " +
                Convert.ToBase64String(secondEncrypted) + "\n" +
                "Результат криптоаналізу: " +
                Encoding.UTF8.GetString(result);
        }
    }
}
