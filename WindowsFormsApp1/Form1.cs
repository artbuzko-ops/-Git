using System;
using System.Drawing;
using System.Windows.Forms;
namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private Label label;
        private TextBox textBox;
        private Button yesButton;
        private Button noButton;
        private double InputNumber;
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            label = new Label();
            label.Text = "іди в пізду";
            label.Location = new Point(50, 20);
            label.AutoSize = true;
            this.Controls.Add(label);
            textBox = new TextBox();
            textBox.Location = new Point(50, 50);
            textBox.Width = 200;
            this.Controls.Add(textBox);
            yesButton = new Button();
            yesButton.Text = "Так";
            yesButton.Location = new Point(50, 120);
            yesButton.Click += YesButton_Click;
            this.Controls.Add(yesButton);
            noButton = new Button();
            noButton.Text = "Ні";
            noButton.Location = new Point(150, 120);
            noButton.Click += NoButton_Click;
            this.Controls.Add(noButton);
        }
        private void YesButton_Click(object sender, EventArgs e)
        {
            InputNumber = double.Parse(textBox.Text);
            InputNumber++;
            textBox.Text = InputNumber.ToString();
        }
        private void NoButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}