namespace Assignment_4._1._2
{
    public partial class Form1 : Form
    {
        private readonly ICalculator _calc = new CalcMethods();

        public Form1()
        {
            InitializeComponent();
        }

        private bool TryGetInputs(out double a, out double b)
        {
            bool okA = double.TryParse(txtA.Text, out a);
            bool okB = double.TryParse(txtB.Text, out b);

            if (!okA || !okB)
            {
                MessageBox.Show("Please enter valid numbers in both input boxes.",
                                "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtResult.Clear();
                return false;
            }
            return true;
        }

        private void ShowResult(double value)
        {
            txtResult.Text = value.ToString();
        }

        private void SetLastOperation(Button opButton)
        {
            // Pressing Enter will trigger whichever operation button was last used
            this.AcceptButton = opButton;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SetLastOperation(btnAdd);
            if (!TryGetInputs(out double a, out double b)) return;
            ShowResult(_calc.Add(a, b));
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            SetLastOperation(btnSubtract);
            if (!TryGetInputs(out double a, out double b)) return;
            ShowResult(_calc.Subtract(a, b));
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            SetLastOperation(btnMultiply);
            if (!TryGetInputs(out double a, out double b)) return;
            ShowResult(_calc.Multiply(a, b));
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            SetLastOperation(btnDivide);
            if (!TryGetInputs(out double a, out double b)) return;
            try
            {
                ShowResult(_calc.Divide(a, b));
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message, "Math error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtResult.Clear();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            txtResult.Clear();
            txtA.Focus();

            // Reset Enter to Add by default after clearing
            this.AcceptButton = btnAdd;
        }
    }
}