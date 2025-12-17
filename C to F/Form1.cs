namespace C_to_F
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double celsius = Convert.ToDouble(textBox1.Text);
            double fahrenheit = CelsiusToFahrenheit(celsius);
            textBox4.Text = fahrenheit.ToString();

            double celsius2 = Convert.ToDouble(textBox2.Text);
            double fahrenheit2 = CelsiusToFahrenheit(celsius2);
            textBox3.Text = fahrenheit2.ToString();

            double celsius3 = Convert.ToDouble(textBox6.Text);
            double fahrenheit3 = CelsiusToFahrenheit(celsius3);
            textBox5.Text = fahrenheit3.ToString();


        }

        public double CelsiusToFahrenheit(double celsius)
        {
            double fahrenheit = 32 + celsius * (9.0 / 5.0);
            return fahrenheit;
        }

        public double CelsiusToFahrenheit1(double celsius2)
        {
            double fahrenheit = 32 + celsius2 * (9.0 / 5.0);
            return fahrenheit;
        }

        public double CelsiusToFahrenheit2(double celsius3)
        {
            double fahrenheit = 32 + celsius3 * (9.0 / 5.0);
            return fahrenheit;
        }






        private void button2_Click_1(object sender, EventArgs e)
        {
            double fahrenheit = Convert.ToDouble(textBox4.Text);
            double celsius = FahrenheitToCelsius(fahrenheit);
            textBox1.Text = celsius.ToString();

            double fahrenheit2 = Convert.ToDouble(textBox3.Text);
            double celsius2 = FahrenheitToCelsius2(fahrenheit2);
            textBox2.Text = celsius2.ToString();

            double fahrenheit3 = Convert.ToDouble(textBox5.Text);
            double celsius3 = FahrenheitToCelsius3(fahrenheit3);
            textBox6.Text = celsius3.ToString();
        }


        public double FahrenheitToCelsius(double fahrenheit)
        {
            double celsius = (fahrenheit - 32) * 5.0 / 9.0;
            return celsius;
        }
        public double FahrenheitToCelsius2(double fahrenheit2)
        {
            double celsius = (fahrenheit2 - 32) * 5.0 / 9.0;
            return celsius;
        }
        public double FahrenheitToCelsius3(double fahrenheit3)
        {
            double celsius = (fahrenheit3 - 32) * 5.0 / 9.0;
            return celsius;
        }
    }
}
