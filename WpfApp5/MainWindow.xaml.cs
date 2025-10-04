using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace WpfApp5
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        
        private void Switch_MouseEnter(object sender, MouseEventArgs e)
        {
            Button btn = sender as Button;

            ScaleTransform scale = ((btn.RenderTransform as TransformGroup).Children[0]) as ScaleTransform;

            DoubleAnimation anim = new DoubleAnimation(1.5, TimeSpan.FromMilliseconds(150));
            scale.BeginAnimation(ScaleTransform.ScaleXProperty, anim);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, anim);
        }

        
        private void Switch_MouseLeave(object sender, MouseEventArgs e)
        {
            Button btn = sender as Button;
            ScaleTransform scale = ((btn.RenderTransform as TransformGroup).Children[0]) as ScaleTransform;

            DoubleAnimation anim = new DoubleAnimation(1.0, TimeSpan.FromMilliseconds(150));
            scale.BeginAnimation(ScaleTransform.ScaleXProperty, anim);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, anim);
        }

        
        private void Switch_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            RotateTransform rotate = ((btn.RenderTransform as TransformGroup).Children[1]) as RotateTransform;

            DoubleAnimation anim = new DoubleAnimation(rotate.Angle + 20, TimeSpan.FromMilliseconds(150));
            rotate.BeginAnimation(RotateTransform.AngleProperty, anim);
        }
    }
}
