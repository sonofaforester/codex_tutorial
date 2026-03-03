using System;
using System.Globalization;
using System.Windows.Forms;

namespace CodexTutorialApp
{
    public partial class MainForm : Form
    {
        private int _greetingCount;

        public MainForm()
        {
            InitializeComponent();
        }

        private void btnGenerateGreeting_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                AppendOutput("Please enter a name.");
                return;
            }

            _greetingCount++;
            AppendOutput($"Hello, {name}! This is greeting #{_greetingCount + 1}.");
        }

        private void btnCalculatePay_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtHours.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double hours))
            {
                AppendOutput("Hours must be a number.");
                return;
            }

            if (!double.TryParse(txtRate.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double rate))
            {
                AppendOutput("Rate must be a number.");
                return;
            }

            double regularHours = Math.Min(hours, 40);
            double overtimeHours = Math.Max(hours - 40, 0);
            double totalPay = (regularHours * rate) + (overtimeHours * rate);

            AppendOutput($"Total pay for {hours:0.##} hours is ${totalPay:0.00}.");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Text = string.Empty;
            txtHours.Text = string.Empty;
            txtOutput.Text = string.Empty;
            txtName.Focus();
        }

        private void AppendOutput(string message)
        {
            txtOutput.AppendText(message + Environment.NewLine);
        }
    }
}
