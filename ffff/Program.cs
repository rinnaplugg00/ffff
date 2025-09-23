////Уровень А:Базовый,Первое
using System;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public class MainForm : Form
    {
        private Button button;

        public MainForm()
        {
            // Создание кнопки
            button = new Button();
            button.Text = "Нажми меня";
            button.Size = new System.Drawing.Size(120, 40);
            button.Location = new System.Drawing.Point(50, 50);

            // Обработчик события клика
            button.Click += (sender, e) =>
            {
                MessageBox.Show("Привет, мир!");
            };

            // Добавляем кнопку на форму
            Controls.Add(button);
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new MainForm());
        }
    }
}




//Уровень Б:Средний,Первое
using System;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public class CalculatorForm : Form
    {
        private TextBox textBox1;
        private TextBox textBox2;
        private Button buttonAdd;
        private Button buttonSub;
        private Label resultLabel;

        public CalculatorForm()
        {
            //  Поле ввода 1
            textBox1 = new TextBox();
            textBox1.Location = new System.Drawing.Point(20, 20);
            textBox1.Width = 100;

            // Поле ввода 2
            textBox2 = new TextBox();
            textBox2.Location = new System.Drawing.Point(140, 20);
            textBox2.Width = 100;

            // Кнопка сложения
            buttonAdd = new Button();
            buttonAdd.Text = "+";
            buttonAdd.Location = new System.Drawing.Point(20, 60);
            buttonAdd.Click += (s, e) =>
            {
                if (double.TryParse(textBox1.Text, out double a) && double.TryParse(textBox2.Text, out double b))
                {
                    resultLabel.Text = "Результат: " + (a + b);
                }
                else
                {
                    MessageBox.Show("Введите числа!");
                }
            };

            // Кнопка вычитания
            buttonSub = new Button();
            buttonSub.Text = "-";
            buttonSub.Location = new System.Drawing.Point(100, 60);
            buttonSub.Click += (s, e) =>
            {
                if (double.TryParse(textBox1.Text, out double a) && double.TryParse(textBox2.Text, out double b))
                {
                    resultLabel.Text = "Ðåçóëüòàò: " + (a - b);
                }
                else
                {
                    MessageBox.Show("Ââåäèòå ÷èñëà!");
                }
            };

            // Метка для результата
            resultLabel = new Label();
            resultLabel.Text = "Результат:";
            resultLabel.Location = new System.Drawing.Point(20, 100);
            resultLabel.AutoSize = true;

            // Добавляем элементы на форму
            Controls.Add(textBox1);
            Controls.Add(textBox2);
            Controls.Add(buttonAdd);
            Controls.Add(buttonSub);
            Controls.Add(resultLabel);
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new CalculatorForm());
        }
    }
}



//Уровень В:Продвинутый,пяттое
using System;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public class GuessForm : Form
    {
        private TextBox inputBox;
        private Button guessButton;
        private Label resultLabel;
        private int secretNumber;
        private Random rnd;

        public GuessForm()
        {
            rnd = new Random();
            secretNumber = rnd.Next(1, 101); // число от 1 до 100

            // Поле ввода
            inputBox = new TextBox();
            inputBox.Location = new System.Drawing.Point(20, 20);
            inputBox.Width = 100;

            // Кнопка "Угадать"
            guessButton = new Button();
            guessButton.Text = "Угадать";
            guessButton.Location = new System.Drawing.Point(140, 20);
            guessButton.Click += GuessButton_Click;

            // Метка результата
            resultLabel = new Label();
            resultLabel.Text = "Я загадал число от 1 до 100.";
            resultLabel.Location = new System.Drawing.Point(20, 60);
            resultLabel.AutoSize = true;

            // Добавляем элементы на форму
            Controls.Add(inputBox);
            Controls.Add(guessButton);
            Controls.Add(resultLabel);
        }

        private void GuessButton_Click(object sender, EventArgs e)
        {
            if (int.TryParse(inputBox.Text, out int userNumber))
            {
                if (userNumber < secretNumber)
                {
                    resultLabel.Text = "Моё число больше!";
                }
                else if (userNumber > secretNumber)
                {
                    resultLabel.Text = "Моё число меньше!";
                }
                else
                {
                    MessageBox.Show("Поздравляю Ты угадал число");
                    secretNumber = rnd.Next(1, 101); // загадываем новое число
                    resultLabel.Text = "Я загадал новое число от 1 до 100.";
                }
            }
            else
            {
                MessageBox.Show("Введите целое число!");
            }
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new GuessForm());
        }
    }
}
