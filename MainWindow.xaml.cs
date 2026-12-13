using System.Windows;

namespace ProjectLis
{
    public partial class MainWindow : Window
    {
        private readonly DeleteDialog dialog = new DeleteDialog();
        private int count;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += (_, _) => dialog.Owner = this;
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
