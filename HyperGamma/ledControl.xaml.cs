using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HyperGamma
{
    public partial class LedControl : UserControl
    {
        // Propriété pour définir la couleur de la LED
        public static readonly DependencyProperty LedColorProperty =
            DependencyProperty.Register("LedColor", typeof(Color), typeof(LedControl),
                new PropertyMetadata(Colors.Green, OnLedPropertiesChanged));

        public Color LedColor
        {
            get { return (Color)GetValue(LedColorProperty); }
            set { SetValue(LedColorProperty, value); }
        }

        // Propriété pour définir si la LED est ON ou OFF
        public static readonly DependencyProperty IsOnProperty =
            DependencyProperty.Register("IsOn", typeof(bool), typeof(LedControl),
                new PropertyMetadata(true, OnLedPropertiesChanged));

        public bool IsOn
        {
            get { return (bool)GetValue(IsOnProperty); }
            set { SetValue(IsOnProperty, value); }
        }

        private static void OnLedPropertiesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = d as LedControl;
            if (control != null)
            {
                control.UpdateLedState();
            }
        }

        private void UpdateLedState()
        {
            if (IsOn)
            {
                // LED allumée
                LedEllipse.Fill = new SolidColorBrush(LedColor);
                if (LedColor == Colors.Green)
                {
                    LedGlowEffect.Color = Colors.LimeGreen; // Glow reste en LimeGreen pour une meilleure visibilité
                }
                else
                {
                    LedGlowEffect.Color = LedColor;
                }
                LedGlowEffect.Opacity = 1; // Glow visible
                BrillianceEffect.Opacity = 0.6; // Brilliance à 100%
                GlowColor.Color = Color.FromArgb(128, LedColor.R, LedColor.G, LedColor.B);
            }
            else
            {
                // LED éteinte
                Color dimmedColor = Color.FromArgb(255, (byte)(LedColor.R * 0.4), (byte)(LedColor.G * 0.4), (byte)(LedColor.B * 0.4));
                LedEllipse.Fill = new SolidColorBrush(dimmedColor);
                LedGlowEffect.Opacity = 0; // Désactiver le Glow
                BrillianceEffect.Opacity = 0.3; // Brilliance à 30%
                GlowColor.Color = Color.FromArgb(0, 0, 0, 0); // Supprimer la lueur externe
            }
        }

        public LedControl()
        {
            InitializeComponent();
            UpdateLedState();
        }
    }
    public class PercentageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double original && parameter is string paramStr &&
                double.TryParse(paramStr, out double factor))
            {
                return original * factor;
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
