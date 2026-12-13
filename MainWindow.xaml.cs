using System.Windows;


namespace ProjectLis
{
    public partial class MainWindow : Window
    {
        private int count;

        public MainWindow()
        {
            InitializeComponent(); 
            OpenDialogButton.Click += OpenDialog;
        }

        private void OpenDialog(object sender, RoutedEventArgs e)
        {
#warning Создание диалогового окна должно быть только один раз - явно
            var dialog = new DeleteDialog { Owner = this };
            dialog.ShowDialog();
            if (!dialog.Cancel)
            {
                count++;
                CountText.Text = count.ToString();
            }
        }
    }
}
