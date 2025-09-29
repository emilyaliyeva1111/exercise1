using System.Text.RegularExpressions;

namespace exercise
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text;

            if (password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters long.");
                return;
            }

            if (!password.Any(char.IsUpper))
            {
                MessageBox.Show("Password must contain at least one uppercase letter (A-Z).");
                return;
            }

            if (!password.Any(char.IsLower))
            {
                MessageBox.Show("Password must contain at least one lowercase letter (a-z).");
                return;
            }

            if (!password.Any(char.IsDigit))
            {
                MessageBox.Show("Password must contain at least one digit (0-9).");
                return;
            }

            if (!Regex.IsMatch(password, @"[@#$%\!\*]"))
            {
                MessageBox.Show("Password must contain at least one special character (@, #, $, %, !, *).");
                return;
            }

            if (ContainsSequential(password))
            {
                MessageBox.Show("Password must not contain consecutive sequences like 123 or abc.");
                return;
            }

            MessageBox.Show("Password is valid!");
        }
         private bool ContainsSequential(string input)
        {
            string lower = input.ToLower();

            for (int i = 0; i < lower.Length - 2; i++)
            {

                if ((lower[i + 1] == lower[i] + 1) && (lower[i + 2] == lower[i + 1] + 1))
                    return true;
            }
            return false;
        }

    
    }
}
