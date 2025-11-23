using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyecto_9
{
    public class Form1 : Form
    {
        private TextBox display;
        private double firstNumber = 0;
        private string operation = "";
        private bool newOperation = true;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }

        public Form1()
        {
            CreateCalculator();
        }

        private void CreateCalculator()
        {
            this.Text = "Calculadora - Proyecto 9";
            this.Size = new Size(320, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Display
            display = new TextBox();
            display.Location = new Point(15, 20);
            display.Size = new Size(270, 50);
            display.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            display.TextAlign = HorizontalAlignment.Right;
            display.ReadOnly = true;
            display.BackColor = Color.White;
            display.Text = "0";

            // Botones
            string[] buttons = {
                "C", "±", "%", "÷",
                "7", "8", "9", "×",
                "4", "5", "6", "-",
                "1", "2", "3", "+",
                "0", "", ".", "="
            };

            int x = 15, y = 90;
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i] != "")
                {
                    Button btn = new Button();
                    btn.Text = buttons[i];
                    btn.Size = new Size(60, 55);
                    btn.Location = new Point(x, y);
                    btn.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                    btn.Click += Button_Click;

                    // Estilos de botones
                    if (char.IsDigit(buttons[i][0]) || buttons[i] == ".")
                    {
                        btn.BackColor = Color.White;
                        btn.ForeColor = Color.Black;
                    }
                    else if (buttons[i] == "=")
                    {
                        btn.BackColor = Color.FromArgb(0, 120, 215);
                        btn.ForeColor = Color.White;
                    }
                    else if (buttons[i] == "C")
                    {
                        btn.BackColor = Color.FromArgb(200, 80, 80);
                        btn.ForeColor = Color.White;
                    }
                    else
                    {
                        btn.BackColor = Color.FromArgb(240, 240, 240);
                        btn.ForeColor = Color.Black;
                    }

                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Color.Gray;

                    this.Controls.Add(btn);
                }

                x += 65;
                if ((i + 1) % 4 == 0)
                {
                    x = 15;
                    y += 60;
                }
            }

            // Botón 0 más ancho
            Button zeroBtn = (Button)this.Controls[this.Controls.Count - 5];
            zeroBtn.Size = new Size(125, 55);
            zeroBtn.Location = new Point(15, y - 60);

            this.Controls.Add(display);
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string text = btn.Text;

            if (char.IsDigit(text[0]))
            {
                if (display.Text == "0" || newOperation)
                {
                    display.Text = text;
                    newOperation = false;
                }
                else
                {
                    display.Text += text;
                }
            }
            else if (text == ".")
            {
                if (!display.Text.Contains("."))
                    display.Text += ".";
                newOperation = false;
            }
            else if (text == "C")
            {
                display.Text = "0";
                firstNumber = 0;
                operation = "";
                newOperation = true;
            }
            else if (text == "±")
            {
                if (display.Text != "0")
                {
                    if (display.Text.StartsWith("-"))
                        display.Text = display.Text.Substring(1);
                    else
                        display.Text = "-" + display.Text;
                }
            }
            else if (text == "%")
            {
                double value = double.Parse(display.Text);
                display.Text = (value / 100).ToString();
            }
            else if (text == "=")
            {
                Calculate();
                operation = "";
                newOperation = true;
            }
            else // Operadores: +, -, ×, ÷
            {
                if (!newOperation && operation != "")
                    Calculate();

                firstNumber = double.Parse(display.Text);
                operation = text;
                newOperation = true;
            }
        }

        private void Calculate()
        {
            try
            {
                double secondNumber = double.Parse(display.Text);
                double result = 0;

                switch (operation)
                {
                    case "+": result = firstNumber + secondNumber; break;
                    case "-": result = firstNumber - secondNumber; break;
                    case "×": result = firstNumber * secondNumber; break;
                    case "÷": result = secondNumber != 0 ? firstNumber / secondNumber : 0; break;
                }

                display.Text = result.ToString();
            }
            catch (Exception)
            {
                display.Text = "Error";
            }
        }
    }
}