using System.Diagnostics;

namespace calkulator
{
    public partial class MainPage : ContentPage
    { 
        private double accumulator = 0;
        private double Number = 0;
        private string räknesett = "";
        private string curent_Number = "";

        public MainPage()   
        {  
        InitializeComponent();
        }

        private void NumberButton(object sender, EventArgs e) 
        {
            Button button = (Button)sender;

            curent_Number += button.Text;

            if (double.TryParse(curent_Number, out double input))  
            {
              Number = input;
              EntryCalculations.Text += button.Text;
              EntryResult.Text = Number.ToString();
            }
        }
        //TODO Fixa så att de inte kraschar när jag tycker wupprepat på =
        private void OperatorButton(object sender, EventArgs e)
        {
            if (räknesett != "")
            {
                Calculate();
            }
            else
            {
                accumulator = Number;
                Debug.WriteLine(accumulator);
            }

            Button button = (Button)sender;
            räknesett = button.Text;

            EntryCalculations.Text = $" {räknesett} ";
            curent_Number = "";
        }
        private void EqualButton(object sender, EventArgs e)
        {
            Calculate();
            EntryResult.Text = accumulator.ToString();
            EntryCalculations.Text = accumulator.ToString();
            räknesett = "";
            Number = 0;
        }
        private void Calculate()
        {
            switch (räknesett)
            {
                case "+":
                    Debug.WriteLine(accumulator);
                    accumulator += Number;
                    Debug.WriteLine(accumulator);
                    break;
                case "-":
                    accumulator -= Number;
                    break;
                case "*":
                    accumulator *= Number;
                    break;
                case "/":
                    if (Number == 0) // Hantera division med noll
                    {
                        DisplayAlert("Fel!", "Division med noll är ej tillåtet.", "OK");
                        Clear();
                        return;
                    }
                    accumulator /= Number;
                    break;
            }

            Number = 0;
        }
        private void Decimal_Butten(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(curent_Number))
            {
                curent_Number = "0,";
            }
            else if (!curent_Number.Contains(","))
            {
                curent_Number += ",";
            }

            EntryResult.Text = curent_Number;
            EntryCalculations.Text += ",";
        }
        private void Switch_Button(object sender, EventArgs e) 
        {
            if (Number > 0)
            {
                Number = -Number;
            }
            else if (Number < 0)
            {
                Number = +Number;
            }
            EntryCalculations.Text = $" {Number} ";
            curent_Number = "";
        }
        private void ClearButton(object sender, EventArgs e)
        {
            Clear();
        }
        private void Clear()
        {
            accumulator = 0;
            Number = 0;
            EntryResult.Text = "0";
            räknesett = "";
            EntryCalculations.Text = "";
            curent_Number = "";   
        }
        private void StoreInMemoryButton(object sender, EventArgs e)
        {
            EntryCalculations.Text = "Kommande funktion";
        }
        private void CatchFromMemoryButton(object sender, EventArgs e)
        {
            EntryCalculations.Text = "Kommande funktion";
        }
    }
}
