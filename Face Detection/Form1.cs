using OpenCvSharp;
using OpenCvSharp.Extensions;
using System;
using System.Windows.Forms;

namespace Face_Detection
{
    public partial class Form1 : Form
    {
        VideoCapture camera;
        Mat frame = new Mat();
        bool isRunning = false;

        CascadeClassifier faceDetector = new CascadeClassifier("haarcascade_frontalface_default.xml");

        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            camera = new VideoCapture(0); 
            isRunning = true;

            Application.Idle += ProcessFrame;
        }

        private void ProcessFrame(object sender, EventArgs e)
        {
            if (!isRunning) return;

            camera.Read(frame);
            if (frame.Empty()) return;

            Mat gray = new Mat();
            Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);

            Rect[] faces = faceDetector.DetectMultiScale(
                gray,
                scaleFactor: 1.1,
                minNeighbors: 5,
                minSize: new OpenCvSharp.Size(80, 80)
            );

            foreach (var face in faces)
            {
                Cv2.Rectangle(frame, face, Scalar.Green, 2);
            }

            pictureBox1.Image = BitmapConverter.ToBitmap(frame);
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            isRunning = false;
            Application.Idle -= ProcessFrame;
            camera?.Release();
        }
    }
}