namespace MultiCalculadora
{
    public partial class MultiCalculadora : Form
    {
        public MultiCalculadora()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CalculadoraBasica ventanaCalc = new CalculadoraBasica();

            this.Hide();

            ventanaCalc.ShowDialog();

            this.Show();

        }
    }
}
