namespace GUITask
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int numberA, numberB, numberC;
            try
            {
                numberA = int.Parse(this.txtNumberA.Text);
                numberB = int.Parse(this.txtNumberB.Text);
                numberC = int.Parse(this.txtNumberC.Text);
            }
            catch {
                return;            
            }

            var result = Logic.Compare(numberA, numberB, numberC);

            if (result == null)
            {
                MessageBox.Show("Числа не различны");
            }
            else
            {
                MessageBox.Show("Самое большое число: " + result.Max + "\nСамое маленькое число: " +
                    result.Min + "\nСреднее число: " + result.Avg);
            }
        }
    }
}

public class Result
{
    public int Max;
    public int Min;
    public int Avg;
}

public class Logic
{
    public static Result Compare(int a, int b, int c)
    {
        var max = a;
        var min = a;
        var avg = a;

        if (a == b || a == c || b == c)
        {
            return null;
        }
        else
        {
            if (b > max) max = b;
            if (c > max) max = c;

            if (b < min) min = b;
            if (c < min) min = c;

            if (b != max && b != min) avg = b;
            if (c != max && c != min) avg = c;

        }

        return new Result { Max = max, Min = min, Avg = avg };

    }
}
