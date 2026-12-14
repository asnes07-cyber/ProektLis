using LibraryIEL.CORE.Themes.Data;
using LibraryIEL.CORE.Themes.Palettes;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace ProjectLis
{
    public partial class DeleteDialog : Window
    {
        public bool Cancel { get; private set; } = true;

        public DeleteDialog()
        {
            InitializeComponent();

            Color green = Color.FromRgb(152, 196, 142);
            Color red = Color.FromRgb(230, 70, 93);

            YesButton.SourceBackground.SetActiveSpecrum(SpectrumColor.Default, false);
            YesButton.Background = new QData(green, green, green, green);

            NoButton.SourceBackground.SetActiveSpecrum(SpectrumColor.Default, false);
            NoButton.Background = new QData(red, red, red, red);

            YesButton.BasicActivate += AnswerYes;
            NoButton.BasicActivate += AnswerNo;
        }

        public void Open()
        {
            Cancel = true;
            ShowDialog();
        }

        private void AnswerYes(object sender, MouseButtonEventArgs e)
        {
            Cancel = false;
            Hide();
        }

        private void AnswerNo(object sender, MouseButtonEventArgs e)
        {
            Cancel = true;
            Hide();
        }
    }
}
