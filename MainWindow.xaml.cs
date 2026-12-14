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

            dialog = new DeleteDialog
            {
#warning Не работает
                Owner = this
            };

            OpenDialogButton.Click += OpenDialog;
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
