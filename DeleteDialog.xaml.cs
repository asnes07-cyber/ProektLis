using LibraryIEL.CORE.Themes.Data;
using LibraryIEL.CORE.Themes.Palettes;
using System.Windows.Media;
using System.Windows;
using System.Windows.Input;

namespace ProjectLis
{
    public partial class DeleteDialog : Window
    {
        public bool Cancel { get; private set; } = true;
#warning QuestionLine1 и QuestionLine2 можно объединить
#warning CountPrefix, CountText, CountSuffix можно объединить
#warning DetailsButton, NoButton, YesButton лучше всего сделать в отдельном контейнере
#warning Иконка i, её лучше отображать через изображение
#warning Разметка хорошая, но все элементы вложены только в сам глобальный контейнер, это не совсем удобно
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

        private void Answer(object sender, MouseButtonEventArgs e)
        {
            Cancel = !ReferenceEquals(sender, YesButton);
            Close();
        }
    }
}
