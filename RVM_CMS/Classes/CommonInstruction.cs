using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RVM_CMS
{
    class CommonInstruction
    {
        public static string GenerateIDFromName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return string.Empty;

            string[] words = name.Trim().Split(' ');
            string id = "";

            foreach (string word in words)
            {
                if (!string.IsNullOrEmpty(word))
                {
                    id += char.ToUpper(word[0]);
                }
            }

            return id;
        }

        public static void ResetForm(Control container)
        {
            foreach (Control c in container.Controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).Clear();
                }
                else if (c is ComboBox)
                {
                    ((ComboBox)c).SelectedIndex = -1;
                }
                else if (c is NumericUpDown)
                {
                    ((NumericUpDown)c).Value = 1; // your default quantity
                }
                else if (c.HasChildren)
                {
                    ResetForm(c); // recursive call for nested containers
                }
            }
        }

        public static void AllowNumbersAndDecimal(KeyPressEventArgs e, TextBox txt)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;

            // Prevent more than one decimal point
            if (e.KeyChar == '.' && txt.Text.Contains("."))
                e.Handled = true;

            // Prevent decimal at start
            if (e.KeyChar == '.' && txt.Text.Length == 0)
                e.Handled = true;
        }

        public static void PhoneNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            string text = txt.Text;

            // Allow Backspace
            if (e.KeyChar == (char)Keys.Back)
                return;

            // Allow only digits, except '+' only at the start
            if (!char.IsDigit(e.KeyChar))
            {
                // Allow '+' only if it's the very first character
                if (e.KeyChar == '+' && text.Length == 0)
                    e.Handled = false;
                else
                    e.Handled = true;

                return;
            }

            // If starting with +63
            if (text.StartsWith("+63"))
            {
                // Limit total to 13 characters (+63 + 10 digits)
                if (text.Length >= 13)
                    e.Handled = true;
            }
            // If starting with 09
            else if (text.StartsWith("09"))
            {
                // Limit total to 11 characters
                if (text.Length >= 11)
                    e.Handled = true;
            }
            else
            {
                // If no prefix yet, only allow '+' or '0' at first position
                if (text.Length == 0 && (e.KeyChar != '+' && e.KeyChar != '0'))
                    e.Handled = true;

                // If starts with 0, second char must be 9
                if (text.Length == 1 && text.StartsWith("0") && e.KeyChar != '9')
                    e.Handled = true;
            }
        }

        public static void PhoneNumber_TextChanged(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;

            // Remove unwanted pasted characters (letters, spaces, symbols)
            string filtered = new string(txt.Text.Where(c => char.IsDigit(c) || c == '+').ToArray());

            if (txt.Text != filtered)
            {
                int pos = txt.SelectionStart;
                txt.Text = filtered;
                txt.SelectionStart = pos > 0 ? pos - 1 : 0;
            }

            // Enforce length limit after paste
            if (txt.Text.StartsWith("+64") && txt.Text.Length > 13)
                txt.Text = txt.Text.Substring(0, 13);
            else if (txt.Text.StartsWith("09") && txt.Text.Length > 11)
                txt.Text = txt.Text.Substring(0, 11);
        }

        public static void EnableCtrlBackspace(TextBox txt)
        {
            txt.KeyDown += new KeyEventHandler(CtrlBackspace_KeyDown);
        }

        private static void CtrlBackspace_KeyDown(object sender, KeyEventArgs e)
        {
            TextBox txt = sender as TextBox;

            // Check if Ctrl + Backspace is pressed
            if (e.Control && e.KeyCode == Keys.Back)
            {
                int pos = txt.SelectionStart;

                if (pos > 0)
                {
                    string text = txt.Text;

                    // Find the position of the last "word break"
                    int newPos = pos - 1;

                    // Skip any spaces immediately before cursor
                    while (newPos > 0 && char.IsWhiteSpace(text[newPos - 1]))
                        newPos--;

                    // Move backward until another whitespace or start
                    while (newPos > 0 && !char.IsWhiteSpace(text[newPos - 1]))
                        newPos--;

                    // Remove from newPos up to cursor
                    txt.Text = text.Remove(newPos, pos - newPos);
                    txt.SelectionStart = newPos;
                }

                // Prevent default Backspace beep
                e.SuppressKeyPress = true;
            }
        }

    }
}
