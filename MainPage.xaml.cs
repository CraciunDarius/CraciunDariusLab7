namespace CraciunDariusLab7
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Apăsat {count} dată";
            else
                CounterBtn.Text = $"Apăsat de {count} ori";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }
    }

}
