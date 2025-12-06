using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using OpenCvSharp;

namespace MathSolverAI
{
    public class TrainingData
    {
        public string Label { get; set; } = "";
        public byte[] Pixels { get; set; } = new byte[0];
    }

    public class SimpleKNN
    {
        private List<TrainingData> dataset = new List<TrainingData>();
        private const int IMG_SIZE = 30; 

    
        public void Train(string datasetPath)
        {
            dataset.Clear();

            if (!Directory.Exists(datasetPath))
                throw new Exception("Veri seti klasörü bulunamadı!");

            string[] subfolders = Directory.GetDirectories(datasetPath);

            foreach (var folder in subfolders)
            {
                string label = Path.GetFileName(folder);
                string[] files = Directory.GetFiles(folder, "*.png");

                foreach (var file in files)
                {
                   
                    Mat img = Cv2.ImRead(file, ImreadModes.Grayscale);

                
                    dataset.Add(new TrainingData
                    {
                        Label = label,
                        Pixels = PreprocessImage(img)
                    });
                }
            }
        }

       
        public string Predict(Mat inputImage)
        {
            if (dataset.Count == 0) return "?";

            byte[] inputPixels = PreprocessImage(inputImage);
            string bestLabel = "";
            double minDistance = double.MaxValue;

            foreach (var data in dataset)
            {
                double distance = CalculateDistance(inputPixels, data.Pixels);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    bestLabel = data.Label;
                }
            }
            return bestLabel;
        }

     
        private byte[] PreprocessImage(Mat img)
        {
           
            Mat binary = new Mat();
      
            if (img.Channels() == 1)
                Cv2.Threshold(img, binary, 127, 255, ThresholdTypes.BinaryInv);
            else
            {
                Mat gray = new Mat();
                Cv2.CvtColor(img, gray, ColorConversionCodes.BGR2GRAY);
                Cv2.Threshold(gray, binary, 127, 255, ThresholdTypes.BinaryInv);
            }

          
            Rect boundingBox = Cv2.BoundingRect(binary);
            Mat cropped;
            if (boundingBox.Width > 0 && boundingBox.Height > 0)
                cropped = new Mat(binary, boundingBox);
            else
                cropped = binary;

          
            int maxDim = Math.Max(cropped.Width, cropped.Height);
            double scale = (double)IMG_SIZE / maxDim;

            int newWidth = (int)(cropped.Width * scale);
            int newHeight = (int)(cropped.Height * scale);

          
            if (newWidth == 0) newWidth = 1;
            if (newHeight == 0) newHeight = 1;

            Mat resized = new Mat();
            Cv2.Resize(cropped, resized, new OpenCvSharp.Size(newWidth, newHeight));

        
            Mat finalImg = new Mat(new OpenCvSharp.Size(IMG_SIZE, IMG_SIZE), MatType.CV_8UC1, new Scalar(0));

           
            int x = (IMG_SIZE - newWidth) / 2;
            int y = (IMG_SIZE - newHeight) / 2;

           
            Mat roi = finalImg.RowRange(y, y + newHeight).ColRange(x, x + newWidth);
            resized.CopyTo(roi);

           
            byte[] pixels = new byte[IMG_SIZE * IMG_SIZE];
            Marshal.Copy(finalImg.Data, pixels, 0, pixels.Length);

            return pixels;
        }

      
        private double CalculateDistance(byte[] img1, byte[] img2)
        {
            double sum = 0;
            for (int i = 0; i < img1.Length; i++)
            {
              
                double diff = img1[i] - img2[i];
                sum += diff * diff;
            }
            return Math.Sqrt(sum);
        }
    }
}