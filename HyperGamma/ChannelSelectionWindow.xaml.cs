using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static HyperGamma.Classes.dpp_qdc;

namespace HyperGamma
{
    /// <summary>
    /// Interaction logic for ChannelSelectionWindow.xaml
    /// </summary>
    public partial class ChannelSelectionWindow : Window
    {
        private Dictionary<int, bool> channelStates = new Dictionary<int, bool>();

        public Dictionary<int, bool> ChannelStates => channelStates;
        public ChannelSelectionWindow()
        {
            InitializeComponent();

            for (int ch = 0; ch < MAX_CHANNELS / 2; ch++)
            {
                Button btn = new Button
                {
                    Name = $"GammaCH{ch}Button",
                    Content = $"CH{ch}",
                    Height = 30,
                    Width = 90,
                    Margin = new Thickness(2)
                };
                btn.Click += GammaCHButton_Click;

                // Add to a StackPanel named `ChannelButtonPanel`
                ChannelButtonPanel.Children.Add(btn);

                // Also init state
                channelStates[ch] = false;
            }
        }
        private void GammaCHButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                // Extract channel number from button name (e.g. "GammaCH3Button" => 3)
                string name = btn.Name;
                Match match = Regex.Match(name, @"GammaCH(\d+)Button");
                if (match.Success && int.TryParse(match.Groups[1].Value, out int channel))
                {
                    bool isOn = channelStates[channel];
                    channelStates[channel] = !isOn;

                    btn.Background = (Brush)this.Resources[isOn ? "GreyBackground" : "myDarkBlue"];
                }
            }
        }

        private void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            // Par exemple, fermer la fenêtre et retourner la sélection
            this.DialogResult = true;
            this.Close();
        }
    }
}
