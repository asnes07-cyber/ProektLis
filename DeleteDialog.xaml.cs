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

        private readonly double DialogWidth;
        private readonly double DialogHeight;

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

            DialogWidth = Width;
            DialogHeight = Height;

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
            AnimationOpacity.Completed += AnimationOpacityCompletedHandler;
        }

        private void AnimationOpacityCompletedHandler(object? sender, EventArgs e)
        {
            Opacity = 0d;
            TaskAwaiter?.TrySetResult();
        }

        public void Open()
        {
            if (IsOpen) return;
            Cancel = true;
            BeginAnimation(WidthProperty, null);
            BeginAnimation(HeightProperty, null);
            BeginAnimation(OpacityProperty, null);

            Width = DialogWidth;
            Height = DialogHeight;
            Opacity = 0d;

            TimeSpan duration = TimeSpan.FromMilliseconds(200);
#warning Нужно чтобы анимирование размера начиналось с 0 и по центру самого окна, это надо сделать по другому
#warning Дам наводку - это не через свойства окна надо делать
            ManagerAnimation.AnimateTakingZeroFromTo(this, WidthProperty, DialogWidth * 0.9, DialogWidth, duration);
            ManagerAnimation.AnimateTakingZeroFromTo(this, HeightProperty, DialogHeight * 0.9, DialogHeight, duration);
            ManagerAnimation.AnimateTakingZeroFromTo(this, OpacityProperty, 0d, 1d, duration);

            IsOpen = true;
            ShowDialog();
        }

        private async void AnswerYes(object sender, MouseButtonEventArgs e)
        {
            if (!IsOpen || TaskAwaiter != null) return;

            Cancel = false;
            TaskAwaiter = new();
            BeginAnimation(OpacityProperty, AnimationOpacity);
            await TaskAwaiter.Task;
            Hide();
            TaskAwaiter = null;
            IsOpen = false;
        }

        private async void AnswerNo(object sender, MouseButtonEventArgs e)
        {
            if (!IsOpen || TaskAwaiter != null) return;

            Cancel = true;
            TaskAwaiter = new();
            BeginAnimation(OpacityProperty, AnimationOpacity);
            await TaskAwaiter.Task;
            Hide();
            TaskAwaiter = null;
            IsOpen = false;
        }
    }
}
