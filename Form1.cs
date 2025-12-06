using System;
using System.Data; 
using System.Drawing;
using System.Linq; 
using System.Windows.Forms;
using System.IO;

using OpenCvSharp;
using OpenCvSharp.Extensions;

using System.Text.RegularExpressions;

namespace MathSolverAI
{
    public partial class Form1 : Form
    {
      
        Mat originalImage;

     
        SimpleKNN aiBrain = new SimpleKNN();
        bool isTrained = false;

        public Form1()
        {
            InitializeComponent();
        }

  
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
             
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string datasetPath = Path.Combine(desktopPath, "MathDataset");

         
                if (!Directory.Exists(datasetPath))
                {
                    string oneDrivePath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                    datasetPath = Path.Combine(oneDrivePath, "MathDataset");
                }

              
                aiBrain.Train(datasetPath);
                isTrained = true;
                this.Text = "MathSolverAI (Yapay Zeka Hazýr!)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eðitim Hatasý!\n\nMasaüstünde 'MathDataset' klasörü olduðundan emin olun.\n\nHata Detayý: " + ex.Message);
            }
        }


        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Resim Dosyalarý|*.jpg;*.png;*.jpeg;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    originalImage = Cv2.ImRead(ofd.FileName);
                    if (originalImage.Empty()) return;
                    pictureBox1.Image = originalImage.ToBitmap();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim yükleme hatasý: " + ex.Message);
            }
        }

    
        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (originalImage == null || originalImage.Empty())
            {
                MessageBox.Show("Lütfen önce resim yükleyin.");
                return;
            }

            try
            {
              
                Mat grayImage = new Mat();
                Cv2.CvtColor(originalImage, grayImage, ColorConversionCodes.BGR2GRAY);

                Mat binaryImage = new Mat();
                
                Cv2.Threshold(grayImage, binaryImage, 150, 255, ThresholdTypes.BinaryInv);

             
                OpenCvSharp.Point[][] contours;
                HierarchyIndex[] hierarchy;
                Cv2.FindContours(binaryImage, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

               
                var sortedContours = contours
                    .Select(c => new { Contour = c, Rect = Cv2.BoundingRect(c) })
                    .OrderBy(x => x.Rect.X) 
                    .ToList();

                Mat resultImage = originalImage.Clone();
                string equation = ""; 

            
                foreach (var item in sortedContours)
                {
                    Rect rect = item.Rect;

                    if (rect.Width > 10 && rect.Height > 10)
                    {
             
                        Cv2.Rectangle(resultImage, rect, Scalar.LightGreen, 2);

             
                        if (isTrained)
                        {
                          
                            Mat roi = new Mat(binaryImage, rect);

                            string prediction = aiBrain.Predict(roi);

                            Cv2.PutText(resultImage, prediction, new OpenCvSharp.Point(rect.X, rect.Y - 5),
                                HersheyFonts.HersheySimplex, 0.8, Scalar.Red, 2);

                            equation += prediction;
                        }
                    }
                }

              
                pictureBox1.Image = resultImage.ToBitmap();

          
                if (!string.IsNullOrEmpty(equation))
                {
                    string result = CalculateResult(equation);

                    MessageBox.Show($"Okunan Ýþlem: {equation}\n\nSONUÇ: {result}",
                        "Matematik Çözücü", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ýþleme hatasý: " + ex.Message);
            }
        }

        private string CalculateResult(string equation)
        {
            try
            {
             
                equation = equation.Replace("gecici", "+");

 
                equation = equation.Replace("+", "TEMP_PLUS");

               
                equation = equation.Replace("plus", "2");
                equation = equation.Replace("klas", "2");
                equation = equation.Replace("?", "2");

            
                equation = equation.Replace("TEMP_PLUS", "+");

                
                if (equation.Contains("+"))
                {
                    string[] parts = equation.Split('+');
                    double sum = 0;

                    foreach (string part in parts)
                    {
                        // Sadece rakamlarý al (harfleri temizle)
                        string cleanPart = System.Text.RegularExpressions.Regex.Replace(part, "[^0-9]", "");

                        if (double.TryParse(cleanPart, out double num))
                        {
                            sum += num;
                        }
                    }
                    return sum.ToString();
                }

                return "0";
            }
            catch
            {
                return "Hata";
            }
        }
    }
}