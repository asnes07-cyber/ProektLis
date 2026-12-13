using LibraryIEL.CORE.Themes.Data;
using LibraryIEL.CORE.Themes.Palettes;
using System.ComponentModel;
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

            NoButton.BasicActivate += Answer;
            YesButton.BasicActivate += Answer;
        }

        public void Open()
        {
            Cancel = true;
            ShowDialog();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (IsVisible)
            {
                e.Cancel = true;
                Hide();
            }

            base.OnClosing(e);
        }

        private void Answer(object sender, MouseButtonEventArgs e)
        {
            Cancel = !ReferenceEquals(sender, YesButton);
            Hide();
        }
    }
}
