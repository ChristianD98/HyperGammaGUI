using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tinkerforge;

namespace HyperGamma
{
    class ThermalCameraManager
    {
        private const string HOST = "localhost"; // Adresse du Brick Daemon
        private const int PORT = 4223;
        private const string UID = "RkH"; // Remplace par ton UID

        private IPConnection ipcon;
        private BrickletThermalImaging thermalImaging;
        public BrickletThermalImaging ti => thermalImaging;
        public bool Connected = false;

        public event Action<byte[]> ImageUpdated; // Événement pour envoyer l'image à l'interface WPF

        private byte[] paletteR = new byte[256];
        private byte[] paletteG = new byte[256];
        private byte[] paletteB = new byte[256];
        private void CreateThermalImageColorPalette()
        {
            // The palette is gnuplot's PM3D palette.
            for (int x = 0; x < 256; x++)
            {
                paletteR[x] = System.Convert.ToByte(255 * Math.Sqrt(x / 255.0));
                paletteG[x] = System.Convert.ToByte(255 * Math.Pow(x / 255.0, 3));
                if (Math.Sin(2 * Math.PI * (x / 255.0)) >= 0)
                {
                    paletteB[x] = System.Convert.ToByte(255 * Math.Sin(2 * Math.PI * (x / 255.0)));
                }
                else
                {
                    paletteB[x] = 0;
                }
            }
        }


        public void Connect()
        {
            try
            {
                ipcon = new IPConnection(); // Create IP connection
                thermalImaging = new BrickletThermalImaging(UID, ipcon); // Create device object

                ipcon.Connect(HOST, PORT); // Connect to brickd
                                           // Don't use device before ipcon is connected

                CreateThermalImageColorPalette();
                // Register high contrast image callback to function HighContrastImageCB
                thermalImaging.HighContrastImageCallback += HighContrastImageCB;

                // Enable high contrast image transfer for callback
                thermalImaging.SetImageTransferConfig(BrickletThermalImaging.IMAGE_TRANSFER_CALLBACK_HIGH_CONTRAST_IMAGE);
                thermalImaging.SetResolution(BrickletThermalImaging.RESOLUTION_0_TO_6553_KELVIN);

                Connected = true;

            }
            catch
            {
                int width = 80;
                int height = 60;
                byte[] blackImage = new byte[width * height * 3]; // Image noire en RGB
                ImageUpdated?.Invoke(blackImage);

                Connected = false;
            }


        }
        // Callback qui reçoit les images et les envoie à l'interface WPF
        private void HighContrastImageCB(BrickletThermalImaging sender, byte[] image)
        {
            if (image != null)
            {
                byte[] rgbImage = ConvertToRGBWithPalette(image);
                ImageUpdated?.Invoke(rgbImage);
            }
        }
        private byte[] ConvertToRGBWithPalette(byte[] grayscaleImage)
        {
            byte[] rgbImage = new byte[grayscaleImage.Length * 3]; // 3x plus grand (R, G, B)

            for (int i = 0; i < grayscaleImage.Length; i++)
            {
                byte gray = grayscaleImage[i];

                // Appliquer la palette thermique
                rgbImage[i * 3] = paletteR[gray];
                rgbImage[i * 3 + 1] = paletteG[gray];
                rgbImage[i * 3 + 2] = paletteB[gray];
            }

            return rgbImage;
        }

        public void Disconnect()
        {
            Connected = false;
            ipcon.Disconnect();
        }


    }
}