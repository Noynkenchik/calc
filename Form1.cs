using System.Windows.Forms;

namespace calc
{
    public partial class Form1 : Form
    {
        private bool Continue = false;
        private char _repeatOp;
        private string _repeatOperand = "";

        public Form1()
        {
            InitializeComponent();
            vivod.DragEnter += vvod_DragEnter;
        }

        private bool HasError() =>
            vivod.Text.Contains("??????") || vivod.Text.Contains("??????");

        private void ClearRepeat()
        {
            _repeatOp = '\0';
            _repeatOperand = "";
        }

        private void ResetAfterError()
        {
            vvod.Text = "0";
            vivod.Text = "";
            Continue = false;
            ClearRepeat();
        }

        private void ClearErrorDisplay()
        {
            vvod.Text = "0";
            vivod.Text = "";
            Continue = false;
            ClearRepeat();
        }

        private static bool TryExtractLastBinaryOp(string expr, out char op, out string operand)
        {
            op = '\0';
            operand = "";
            expr = expr.Replace(" ", "");
            int lastOpIdx = -1;
            for (int j = expr.Length - 1; j >= 0; j--)
            {
                char c = expr[j];
                if (c == '+' || c == '*' || c == '/')
                {
                    lastOpIdx = j;
                    break;
                }
                if (c == '-')
                {
                    bool isUnary = j == 0 || "+-*/".Contains(expr[j - 1]);
                    if (!isUnary)
                    {
                        lastOpIdx = j;
                        break;
                    }
                }
            }
            if (lastOpIdx < 0 || lastOpIdx + 1 >= expr.Length) return false;
            op = expr[lastOpIdx];
            operand = expr.Substring(lastOpIdx + 1);
            return operand != "";
        }

        private void ShowResult(calculations calc, string expressionForMemory)
        {
            if (calc.error == "")
            {
                vivod.Text = calc.ToString();
                Continue = true;
                vvod.Text = expressionForMemory;
                var tmp = new memory(expressionForMemory, vivod.Text).ToString();
                if (tmp != "")
                    memory.Items.Add(tmp);
            }
            else
            {
                vivod.Text = calc.error;
                Continue = false;
                ClearRepeat();
            }
        }

        private void ApplyContinueToInput()
        {
            if (!Continue) return;
            vvod.Text = vivod.Text;
            vivod.Text = "";
            Continue = false;
        }

        private void LoadMemoryEntry(string data)
        {
            string[] parts = data.Split('=');
            vvod.Text = parts.Length > 0 ? parts[0].Trim() : "0";
            vivod.Text = parts.Length > 1 ? parts[1].Trim() : "";
            Continue = parts.Length > 1;
            ClearRepeat();
        }

        private void zero_Click(object sender, EventArgs e)
        {
            string d = (sender as Button)!.Text;

            if (HasError() || Continue)
            {
                vvod.Text = "";
                vivod.Text = "";
                Continue = false;
                ClearRepeat();
            }

            if (vvod.Text == "" || vvod.Text == "0")
            {
                vvod.Text = d;
                return;
            }

            vvod.Text += d;

            var s = new exceptions();
            vvod.Text = s.start(vvod.Text);
            vvod.Text = s.nuli(vvod.Text);
            vvod.Text = s.limit(vvod.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            memory.Items.Clear();
        }

        private void memory_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void ravno_Click(object sender, EventArgs e)
        {
            if (Continue && _repeatOp != '\0' && _repeatOperand != ""
                && !string.IsNullOrEmpty(vivod.Text))
            {
                string expr = vivod.Text + _repeatOp + _repeatOperand;
                var repeatCalc = new calculations(expr);
                repeatCalc.operations();
                ShowResult(repeatCalc, expr);
                return;
            }

            var p = new exceptions();
            vvod.Text = p.last(vvod.Text);
            if (string.IsNullOrEmpty(vvod.Text))
            {
                var emptyCalc = new calculations("");
                emptyCalc.operations();
                ShowResult(emptyCalc, "");
                return;
            }

            var calc = new calculations(vvod.Text);
            calc.operations();
            if (calc.error == "" && !TryExtractLastBinaryOp(vvod.Text, out _repeatOp, out _repeatOperand))
                ClearRepeat();
            ShowResult(calc, vvod.Text);
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (HasError())
            {
                ResetAfterError();
                return;
            }

            ApplyContinueToInput();

            var ex = new extras();
            vvod.Text = ex.delete(vvod.Text);
        }

        private void ShowUnaryPreview()
        {
            int opIdx = OperandHelper.FindLastBinaryOperator(vvod.Text);
            if (opIdx >= 0)
            {
                string right = vvod.Text.Substring(opIdx + 1);
                if (calculations.TryParseNum(right, out _))
                    vivod.Text = right;
            }
            else
                vivod.Text = vvod.Text;

            Continue = false;
            ClearRepeat();
        }

        private void ApplyUnaryButton(Func<extras, string, string> apply)
        {
            if (HasError())
                ClearErrorDisplay();
            else
                ApplyContinueToInput();

            var ex = new extras();
            vvod.Text = apply(ex, vvod.Text);
            if (ex.err != "")
            {
                vivod.Text = ex.err;
                Continue = false;
                ClearRepeat();
            }
            else
                ShowUnaryPreview();
        }

        private void kvadrat_Click(object sender, EventArgs e) =>
            ApplyUnaryButton((ex, t) => ex.kv(t));

        private void koren_Click(object sender, EventArgs e) =>
            ApplyUnaryButton((ex, t) => ex.koren(t));

        private void slash_Click(object sender, EventArgs e) =>
            ApplyUnaryButton((ex, t) => ex.slash(t));

        private void CE_Click(object sender, EventArgs e)
        {
            if (HasError())
            {
                ResetAfterError();
                return;
            }

            ApplyContinueToInput();

            var s = new extras();
            vvod.Text = s.CE(vvod.Text);
        }

        private void delenie_Click(object sender, EventArgs e)
        {
            if (HasError())
                ClearErrorDisplay();
            else
                ApplyContinueToInput();

            ClearRepeat();
            vvod.Text += (sender as Button)!.Text;
            var ce = new exceptions();
            vvod.Text = ce.znaki(vvod.Text);
            vvod.Text = ce.limit(vvod.Text);
        }

        private void C_Click(object sender, EventArgs e)
        {
            Continue = false;
            ClearRepeat();
            var c = new extras();
            vvod.Text = c.Cvvod(vvod.Text);
            vivod.Text = c.Cvivod(vvod.Text);
        }

        private void proc_Click(object sender, EventArgs e) =>
            ApplyUnaryButton((ex, t) => ex.procent(t));

        private void otricanie_Click(object sender, EventArgs e)
        {
            if (HasError())
                ClearErrorDisplay();
            else
                ApplyContinueToInput();

            var m = new extras();
            vvod.Text = m.unary(vvod.Text);
        }

        private void zapytaya_Click(object sender, EventArgs e)
        {
            if (HasError())
                ClearErrorDisplay();
            else
                ApplyContinueToInput();

            var zap = new exceptions();
            vvod.Text = zap.zap(vvod.Text);
            vvod.Text = zap.limit(vvod.Text);
        }

        private void memory_MouseDown(object sender, MouseEventArgs e)
        {
            if (memory.SelectedItem != null)
            {
                string data = memory.GetItemText(memory.SelectedItem);
                memory.DoDragDrop(data, DragDropEffects.Copy);
            }
        }

        private void vivod_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.Text) is string text)
                LoadMemoryEntry(text);
        }

        private void vvod_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.Text) is string text)
                LoadMemoryEntry(text);
        }

        private void vvod_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(DataFormats.Text))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void memory_DoubleClick(object sender, EventArgs e)
        {
            if (memory.SelectedItem == null) return;
            LoadMemoryEntry(memory.GetItemText(memory.SelectedItem));
        }

        private void memory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back && memory.SelectedItem != null)
            {
                memory.Items.Remove(memory.SelectedItem);
                e.Handled = true;
            }
        }
    }
}
