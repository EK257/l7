namespace l7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            decimal sum = numericUpDown1.Value;

            decimal dis = Discount(sum);

            label2.Text = "Итого: " + dis + " руб.";
        }

        private decimal Discount(decimal sum)
        {
            if (sum < 1000) 
            {
                return sum;
            }
            else if(sum >= 1000 && sum <= 5000)
            {
                return sum - sum / 100 * 5;
            }
            else
            {
                return sum - sum / 10;
            }
        }
    }
}
