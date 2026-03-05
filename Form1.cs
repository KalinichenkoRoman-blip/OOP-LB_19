using System;
using System.Windows.Forms;

namespace OOP_LB_19
{
    public partial class Form1 : Form
    {
        // Елементи інтерфейсу
        private TextBox txtInput;
        private TextBox txtSearchN;
        private TextBox txtOutput;  
        private ListBox lstResults;
        private Button btnAddString;
        private Button btnCountIdentical;
        private Button btnCountStartWith;
        private Button btnClear;

        private System.Collections.ArrayList stringList;

        public Form1()
        {
            SetupForm();
            stringList = new System.Collections.ArrayList();
        }

        private void SetupForm()
        {
            this.Text = "Лабораторна робота №19 (Варіант 9)";
            this.Size = new System.Drawing.Size(700, 550);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "Робота з рядками символів";
            lblTitle.Location = new System.Drawing.Point(20, 10);
            lblTitle.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
            lblTitle.Size = new System.Drawing.Size(400, 30);
            this.Controls.Add(lblTitle);

            // Введення рядка
            Label lblInput = new Label();
            lblInput.Text = "Введіть рядок:";
            lblInput.Location = new System.Drawing.Point(20, 50);
            lblInput.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(lblInput);

            txtInput = new TextBox();
            txtInput.Location = new System.Drawing.Point(120, 47);
            txtInput.Size = new System.Drawing.Size(400, 20);
            txtInput.Text = "hello world hello";
            this.Controls.Add(txtInput);

            // Кнопка додати рядок
            btnAddString = new Button();
            btnAddString.Text = "Додати рядок";
            btnAddString.Location = new System.Drawing.Point(530, 45);
            btnAddString.Size = new System.Drawing.Size(120, 25);
            btnAddString.Click += BtnAddString_Click;
            this.Controls.Add(btnAddString);

            // Список доданих рядків
            Label lblList = new Label();
            lblList.Text = "Список рядків:";
            lblList.Location = new System.Drawing.Point(20, 80);
            lblList.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(lblList);

            lstResults = new ListBox();
            lstResults.Location = new System.Drawing.Point(20, 100);
            lstResults.Size = new System.Drawing.Size(640, 120);
            lstResults.Font = new System.Drawing.Font("Consolas", 10);
            this.Controls.Add(lstResults);

            // Введення n
            Label lblN = new Label();
            lblN.Text = "n (кількість символів):";
            lblN.Location = new System.Drawing.Point(20, 230);
            lblN.Size = new System.Drawing.Size(150, 20);
            this.Controls.Add(lblN);

            txtSearchN = new TextBox();
            txtSearchN.Location = new System.Drawing.Point(170, 227);
            txtSearchN.Size = new System.Drawing.Size(50, 20);
            txtSearchN.Text = "2";
            this.Controls.Add(txtSearchN);

            // Кнопки для завдань
            btnCountIdentical = new Button();
            btnCountIdentical.Text = "а) Кількість однакових рядків";
            btnCountIdentical.Location = new System.Drawing.Point(20, 260);
            btnCountIdentical.Size = new System.Drawing.Size(200, 30);
            btnCountIdentical.Click += BtnCountIdentical_Click;
            this.Controls.Add(btnCountIdentical);

            btnCountStartWith = new Button();
            btnCountStartWith.Text = "б) Рядки з n однакових символів на початку";
            btnCountStartWith.Location = new System.Drawing.Point(230, 260);
            btnCountStartWith.Size = new System.Drawing.Size(250, 30);
            btnCountStartWith.Click += BtnCountStartWith_Click;
            this.Controls.Add(btnCountStartWith);

            // Кнопка очищення
            btnClear = new Button();
            btnClear.Text = "Очистити все";
            btnClear.Location = new System.Drawing.Point(490, 260);
            btnClear.Size = new System.Drawing.Size(100, 30);
            btnClear.Click += BtnClear_Click;
            this.Controls.Add(btnClear);

            // Поле для результату
            Label lblOutput = new Label();
            lblOutput.Text = "Результат:";
            lblOutput.Location = new System.Drawing.Point(20, 300);
            lblOutput.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(lblOutput);

            // TextBox для результатів 
            txtOutput = new TextBox();
            txtOutput.Location = new System.Drawing.Point(20, 320);
            txtOutput.Size = new System.Drawing.Size(640, 20);
            txtOutput.ReadOnly = true;
            txtOutput.BackColor = System.Drawing.Color.White;
            this.Controls.Add(txtOutput);

            // Інструкція
            Label lblInfo = new Label();
            lblInfo.Text = "Інструкція: Введіть рядки, додавайте їх кнопкою, потім натискайте кнопки завдань";
            lblInfo.Location = new System.Drawing.Point(20, 350);
            lblInfo.Size = new System.Drawing.Size(600, 20);
            lblInfo.ForeColor = System.Drawing.Color.Blue;
            this.Controls.Add(lblInfo);
        }

        private void BtnAddString_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text.Trim();

            if (input == "")
            {
                MessageBox.Show("Введіть рядок!");
                return;
            }

            stringList.Add(input);
            lstResults.Items.Add(input);
            txtInput.Clear();
            txtOutput.Text = $"Додано рядок: \"{input}\"";
        }

        private void BtnCountIdentical_Click(object sender, EventArgs e)
        {
            if (stringList.Count == 0)
            {
                MessageBox.Show("Спочатку додайте рядки до списку!");
                return;
            }

            int identicalCount = 0;
            bool[] counted = new bool[stringList.Count];

            for (int i = 0; i < stringList.Count; i++)
            {
                if (counted[i]) continue;

                int count = 1;
                for (int j = i + 1; j < stringList.Count; j++)
                {
                    if (stringList[i].ToString() == stringList[j].ToString())
                    {
                        count++;
                        counted[j] = true;
                    }
                }

                if (count > 1)
                {
                    identicalCount += count;
                }
            }

            txtOutput.Text = $"Кількість однакових рядків: {identicalCount}";

            // Додаткова інформація
            string result = "Повторюються: ";
            counted = new bool[stringList.Count];
            bool hasDuplicates = false;

            for (int i = 0; i < stringList.Count; i++)
            {
                if (counted[i]) continue;

                int count = 1;
                for (int j = i + 1; j < stringList.Count; j++)
                {
                    if (stringList[i].ToString() == stringList[j].ToString())
                    {
                        count++;
                        counted[j] = true;
                    }
                }

                if (count > 1)
                {
                    if (hasDuplicates) result += ", ";
                    result += $"\"{stringList[i]}\" ({count} разів)";
                    hasDuplicates = true;
                }
            }

            if (!hasDuplicates)
            {
                result = "Повторень немає";
            }

            lstResults.Items.Add(result);
        }

        private void BtnCountStartWith_Click(object sender, EventArgs e)
        {
            if (stringList.Count == 0)
            {
                MessageBox.Show("Спочатку додайте рядки до списку!");
                return;
            }

            int n;
            if (!int.TryParse(txtSearchN.Text, out n) || n <= 0)
            {
                MessageBox.Show("Введіть коректне додатне число n!");
                return;
            }

            int count = 0;
            string result = "";

            for (int i = 0; i < stringList.Count; i++)
            {
                string str = stringList[i].ToString();

                if (str.Length >= n)
                {
                    bool allSame = true;
                    char firstChar = str[0];

                    for (int j = 1; j < n; j++)
                    {
                        if (str[j] != firstChar)
                        {
                            allSame = false;
                            break;
                        }
                    }

                    if (allSame)
                    {
                        count++;
                        result += "\"" + str + "\" ";
                    }
                }
            }

            txtOutput.Text = $"Кількість рядків з {n} однаковими символами на початку: {count}";

            if (count > 0)
            {
                lstResults.Items.Add($"Знайдені рядки: {result}");
            }
            else
            {
                lstResults.Items.Add($"Немає рядків, що починаються з {n} однакових символів");
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            stringList.Clear();
            lstResults.Items.Clear();
            txtOutput.Text = "";
        }
    }
}