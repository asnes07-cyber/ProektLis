using LibraryIEL.CORE.Animation;
using System.Windows;

namespace ProjectLis
{
    public partial class MainWindow : Window
    {
        private readonly DeleteDialog dialog;
        private int count;

        public MainWindow()
        {
            InitializeComponent();
            ManagerAnimation.IsEnabled = true;

            dialog = new();

            OpenDialogButton.Click += OpenDialog;
#warning Программа работает даже при закрытии всех окон
        }

        private void OpenDialog(object sender, RoutedEventArgs e)
        {
            dialog.Open();

            if (!dialog.Cancel)
            {
                count++;
                CountText.Text = count.ToString();
            }
        }
    }
}
