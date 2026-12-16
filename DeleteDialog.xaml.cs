using LibraryIEL.CORE.Animation;
using LibraryIEL.CORE.Themes.Data;
using LibraryIEL.CORE.Themes.Palettes;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ProjectLis
{
    public partial class DeleteDialog : Window
    {
        public bool Cancel { get; private set; } = true;

        private bool IsOpen = false;

        private TaskCompletionSource? TaskAwaiter;

        private DoubleAnimation AnimationOpacity = new()
        {
            From = 1.0,
            To = 0.0,
            Duration = TimeSpan.FromMilliseconds(200),
            FillBehavior = FillBehavior.Stop,
        };

        public DeleteDialog()
        {
            InitializeComponent();

            Color green = Color.FromRgb(152, 196, 142);
            Color red = Color.FromRgb(230, 70, 93);

            Color greenHover = Color.FromRgb(121, 174, 109);
            Color redHover = Color.FromRgb(203, 48, 72);
            Color gray = Color.FromRgb(239, 239, 239);
            Color grayHover = Color.FromRgb(210, 210, 210);

            DetailsButton.SourceBackground.SetActiveSpecrum(SpectrumColor.Default, false);
            DetailsButton.Background = new QData(gray, grayHover, grayHover, grayHover);

            YesButton.SourceBackground.SetActiveSpecrum(SpectrumColor.Default, false);
            YesButton.Background = new QData(green, greenHover, greenHover, greenHover);

            NoButton.SourceBackground.SetActiveSpecrum(SpectrumColor.Default, false);
            NoButton.Background = new QData(red, redHover, redHover, redHover);

            YesButton.BasicActivate += AnswerYes;
            NoButton.BasicActivate += AnswerNo;

            //Loaded += (sender, e) =>
            //{
            //    Opacity = 0d;
            //    UpdateLayout();
            //    ManagerAnimation.AnimateTakingZeroFromTo(this, OpacityProperty, 0d, 1d, TimeSpan.FromMilliseconds(200d));
            //};
            AnimationOpacity.Completed += AnimationOpacityCompletedHandler;
        }

        private void AnimationOpacityCompletedHandler(object? sender, EventArgs e)
        {
            Opacity = 0d;
            IsOpen = false;
            TaskAwaiter?.SetResult();
        }

        public void Open()
        {
            if (IsOpen) return;
            Cancel = true;
#warning Далее тут ->, перед открытием окна сделай так чтобы окно показывалось не резко, а через анимирование менеджера анимаций в самой IEL,
#warning для Opacity, Width, Height
#warning Напишу для 1 свойства Opacity, так как оно реализуется иначе, для остальных по аналогии с тем что ниже.
#warning Opacity должен начинаться анимироваться самым последним!

#warning Тут я показал анимирование, в dialog, свойства Opacity, строго от 0.0, до 1.0. Анимация длится 200 миллисекунд (1/5 секунды)
            ManagerAnimation.AnimateTakingZeroFromTo(this, OpacityProperty, 0d, 1d, TimeSpan.FromMilliseconds(200d));
            IsOpen = true;
            ShowDialog();
        }

        private async void AnswerYes(object sender, MouseButtonEventArgs e)
        {
            Cancel = false;
            TaskAwaiter = new();
            BeginAnimation(OpacityProperty, AnimationOpacity);
            await TaskAwaiter.Task;
            Hide();

        }

        private async void AnswerNo(object sender, MouseButtonEventArgs e)
        {
            Cancel = true;
            TaskAwaiter = new();
            BeginAnimation(OpacityProperty, AnimationOpacity);
            await TaskAwaiter.Task;
            Hide();
        }
    }
}
