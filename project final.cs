using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentAverageCalculator
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new AverageForm());
        }
    }

    public class AverageForm : Form
    {
        private TextBox[] marks = new TextBox[5];
        private TextBox[] hours = new TextBox[5];
        private Label resultLabel;

        public AverageForm()
        {
            Text = "حساب المعدل الفصلي";
            Size = new Size(570, 510);
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Tahoma", 10);

            Label title = new Label();
            title.Text = "نظام حساب المعدل الفصلي";
            title.Font = new Font("Tahoma", 16, FontStyle.Bold);
            title.AutoSize = true;
            title.Location = new Point(155, 20);
            Controls.Add(title);

            Label note = new Label();
            note.Text = "أدخلي علامة كل مساق وعدد ساعاته:";
            note.AutoSize = true;
            note.Location = new Point(300, 75);
            Controls.Add(note);

            AddHeader("المساق", 390, 115);
            AddHeader("العلامة", 245, 115);
            AddHeader("الساعات", 95, 115);

            for (int i = 0; i < 5; i++)
            {
                Label course = new Label();
                course.Text = "المساق " + (i + 1);
                course.AutoSize = true;
                course.Location = new Point(395, 158 + i * 48);
                Controls.Add(course);

                marks[i] = MakeBox(220, 153 + i * 48);
                hours[i] = MakeBox(75, 153 + i * 48);
            }

            Button calculateButton = new Button();
            calculateButton.Text = "احسب المعدل";
            calculateButton.Size = new Size(150, 38);
            calculateButton.Location = new Point(205, 405);
            calculateButton.Click += CalculateAverage;
            Controls.Add(calculateButton);

            resultLabel = new Label();
            resultLabel.Text = "المعدل سيظهر هنا";
            resultLabel.Font = new Font("Tahoma", 12, FontStyle.Bold);
            resultLabel.AutoSize = true;
            resultLabel.Location = new Point(185, 455);
            Controls.Add(resultLabel);
        }

        private void AddHeader(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.AutoSize = true;
            label.Font = new Font("Tahoma", 10, FontStyle.Bold);
            label.Location = new Point(x, y);
            Controls.Add(label);
        }

        private TextBox MakeBox(int x, int y)
        {
            TextBox box = new TextBox();
            box.Size = new Size(90, 27);
            box.Location = new Point(x, y);
            Controls.Add(box);
            return box;
        }

        private void CalculateAverage(object sender, EventArgs e)
        {
            double totalPoints = 0;
            double totalHours = 0;

            for (int i = 0; i < 5; i++)
            {
                double mark;
                double hour;

                if (!double.TryParse(marks[i].Text, out mark) ||
                    !double.TryParse(hours[i].Text, out hour))
                {
                    MessageBox.Show("يرجى إدخال أرقام صحيحة في جميع الخانات.");
                    return;
                }

                if (mark < 0 || mark > 100 || hour <= 0)
                {
                    MessageBox.Show("العلامة يجب أن تكون من 0 إلى 100، والساعات أكبر من صفر.");
                    return;
                }

                totalPoints += mark * hour;
                totalHours += hour;
            }

            double average = totalPoints / totalHours;
            resultLabel.Text = "المعدل الفصلي: " + average.ToString("0.00");
        }
    }
}
