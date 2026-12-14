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

            dialog = new DeleteDialog();

            OpenDialogButton.Click += OpenDialog;
        }

        private void OpenDialog(object sender, RoutedEventArgs e)
        {
            dialog.Owner = this;
            dialog.Open();

            if (!dialog.Cancel)
            {
                count++;
                CountText.Text = count.ToString();
            }
        }
    }
}
