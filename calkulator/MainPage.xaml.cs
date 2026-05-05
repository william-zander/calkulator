using System.Diagnostics;

namespace calkulator
{
    public partial class MainPage : ContentPage
    { 
        private double accumulator  = 0;
        private double number = 0;
        private string arithmetic = "";
        private string current_number = "";

        public MainPage()   
        {  
        InitializeComponent();
        }

        private void NumberButton(object sender, EventArgs e) 
        {
            Button button = (Button)sender;

            current_number += button.Text;
            EntryResult.Text = current_number;
            EntryCalculations.Text += current_number;
        }
        private void OperatorButton(object sender, EventArgs e)
        {
            if (double.TryParse(current_number, out double input)) //gör om användans input till ett nummer som kan användas
            {
                number = input;
            }

            if (arithmetic != "")
            {
                Calculate();
            }
            else
            {
                accumulator  = number;
                Debug.WriteLine(accumulator );
            }

            Button button = (Button)sender;
            arithmetic = button.Text;

            EntryCalculations.Text = $" {arithmetic} ";
            current_number = "";
        }
        private void EqualButton(object sender, EventArgs e)
        {
            Calculate();
            EntryResult.Text = accumulator .ToString();
            EntryCalculations.Text = accumulator .ToString();
            arithmetic = "";
            number = 0;
        }
        private void Calculate()
        {
            switch (arithmetic)
            {
                case "+":
                    Debug.WriteLine(accumulator );
                    accumulator  += number;
                    Debug.WriteLine(accumulator );
                    break;
                case "-":
                    accumulator  -= number;
                    break;
                case "*":
                    accumulator  *= number;
                    break;
                case "/":
                    if (number == 0) // Hantera division med noll
                    {
                        DisplayAlert("Fel!", "Division med noll är ej tillåtet.", "OK");
                        Clear();
                        return;
                    }
                    accumulator  /= number;
                    break;
            }

            number = 0;
        }
        private void DecimalButton(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(current_number))
            {
                current_number = "0,";
            }
            else if (!current_number.Contains(","))
            {
                current_number += ",";
            }

            EntryResult.Text = current_number;
            EntryCalculations.Text += ",";
        }
        private void SwitchButton(object sender, EventArgs e) 
        {
            if (number > 0)
            {
                number = -number;
            }
            else if (number < 0)
            {
                number = +number;
            }
            EntryCalculations.Text = $" {number} ";
            current_number = "";
        }
        private void ClearButton(object sender, EventArgs e)
        {
            Clear();
        }
        private void Clear()
        {
            accumulator  = 0;
            number = 0;
            EntryResult.Text = "0";
            arithmetic = "";
            EntryCalculations.Text = "";
            current_number = "";   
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
