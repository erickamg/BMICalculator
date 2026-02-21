namespace BMICalculator
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            if (double.TryParse(WeightEntry.Text, out double weight) &&
                double.TryParse(HeightEntry.Text, out double height))
            {
                double bmi = weight / (height * height);

                string category = "";

                if (bmi < 18.5)
                    category = "Underweight";
                else if (bmi < 25)
                    category = "Normal weight";
                else if (bmi < 30)
                    category = "Overweight";
                else
                    category = "Obese";

                ResultLabel.Text = $"Your BMI is {bmi:F2}\nCategory: {category}";
            }
            else
            {
                ResultLabel.Text = "Please enter valid numbers.";
            }
        }
    }
}