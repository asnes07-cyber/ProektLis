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

#warning Просто new()
            dialog = new DeleteDialog();

            OpenDialogButton.Click += OpenDialog;
        }

        private void OpenDialog(object sender, RoutedEventArgs e)
        {
#warning Удали этот "Owner" Это же диалогое окно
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
