namespace MauiApp3
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        string gender = "Male";
        double weight = 90;
        double height = 50;

        void OnMaleTapped(object sender, TappedEventArgs args)
        {
            gender = "Male";

            MaleFrame.BorderColor = Colors.Blue;
            FemaleFrame.BorderColor = Colors.Transparent;
        }

        void OnFemaleTapped(object sender, TappedEventArgs args)
        {
            gender = "Female";

            FemaleFrame.BorderColor = Colors.Blue;
            MaleFrame.BorderColor = Colors.Transparent;
        }

        void OnWeightValueChanged(object sender, ValueChangedEventArgs args)
        {
            weight = args.NewValue;
            WeightLabel.Text = $"Weight: {weight:F1} pounds";
        }

        void OnHeightValueChanged(object sender, ValueChangedEventArgs args)
        {
            height = args.NewValue;
            HeightLabel.Text = $"Height: {height:F0} in";
        }

        void OnButtonClicked(object sender, EventArgs args)
        {
            double bmi = weight * 703 / (height * height);

            BmiResultLabel.Text = $"BMI: {bmi:F1}";

            if (gender == "Male")
                if (bmi < 18.5)
                    BmiStatusLabel.Text = "Underweight";
                else if (bmi < 25)
                    BmiStatusLabel.Text = "Normal weight";
                else if (bmi < 30)
                    BmiStatusLabel.Text = "Overweight";
                else
                    BmiStatusLabel.Text = "Obese";
            else
                if (bmi < 18)
                    BmiStatusLabel.Text = "Underweight - Increase calorie intake!";
                else if (bmi < 24)
                    BmiStatusLabel.Text = "Normal weight - Maintain a balanced diet!";
                else if (bmi < 29)
                    BmiStatusLabel.Text = "Overweight - Reduce processed foods!";
                else
                    BmiStatusLabel.Text = "Obese - Consult a doctor!";
        }

    }
}
