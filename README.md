# 🎯 Face Detection App

A real-time face detection desktop application built with **C# Windows Forms** and **OpenCvSharp**. The app accesses your webcam, detects faces frame by frame using the Haar Cascade algorithm, and draws green bounding boxes around detected faces live on screen.

---

## 📸 Features

- Real-time face detection via webcam
- Haar Cascade frontal face classifier (OpenCV built-in model)
- Simple and clean Windows Forms UI
- Start / Stop camera control with a single click
- Live video feed displayed in the application window

---

## 🛠️ Technologies Used

| Technology | Version |
|---|---|
| .NET | 8.0 (Windows) |
| Windows Forms | net8.0-windows |
| OpenCvSharp4 | 4.13.0 |
| OpenCvSharp4.Extensions | 4.13.0 |
| OpenCvSharp4.runtime.win | 4.13.0 |

---

## 🚀 Getting Started

### Prerequisites

- Windows OS
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- A webcam connected to your computer
- Visual Studio 2022 (recommended)

### Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/your-username/face-detection.git
   cd face-detection
   ```

2. Open the solution file in Visual Studio:
   ```
   Face Detection.sln
   ```

3. Restore NuGet packages (Visual Studio does this automatically, or run):
   ```bash
   dotnet restore
   ```

4. Build and run the project:
   ```bash
   dotnet run
   ```

> ⚠️ Make sure `haarcascade_frontalface_default.xml` is in the same directory as the executable. It is included in the project and copied automatically on build.

---

## 📂 Project Structure

```
Face Detection/
├── Face Detection.sln
└── Face Detection/
    ├── Program.cs               # Application entry point
    ├── Form1.cs                 # Main form logic (camera & detection)
    ├── Form1.Designer.cs        # UI layout (auto-generated)
    ├── Face Detection.csproj    # Project configuration & NuGet references
    └── bin/Debug/net8.0-windows/
        └── haarcascade_frontalface_default.xml  # Haar Cascade model file
```

---

## ▶️ How It Works

1. Click **Start Camera** — opens the default webcam (device index 0).
2. Each frame is captured and converted to grayscale.
3. The Haar Cascade classifier scans the frame for faces using:
   - `scaleFactor: 1.1`
   - `minNeighbors: 5`
   - `minSize: 80×80 px`
4. A green rectangle is drawn around each detected face.
5. The processed frame is displayed in the PictureBox.
6. Click **Stop Camera** to release the webcam.

---

## 📦 NuGet Packages

The following packages are used (managed via NuGet):

```xml
<PackageReference Include="OpenCvSharp4" Version="4.13.0.20260330" />
<PackageReference Include="OpenCvSharp4.Extensions" Version="4.13.0.20260330" />
<PackageReference Include="OpenCvSharp4.runtime.win" Version="4.13.0.20260302" />
<PackageReference Include="OpenCvSharp4.Windows" Version="4.13.0.20260302" />
```

---

## ⚙️ Configuration

To use a different camera, change the device index in `Form1.cs`:

```csharp
camera = new VideoCapture(0); // 0 = default webcam, 1 = second camera, etc.
```

To adjust detection sensitivity, modify the `DetectMultiScale` parameters:

```csharp
Rect[] faces = faceDetector.DetectMultiScale(
    gray,
    scaleFactor: 1.1,    // Lower = more sensitive (slower)
    minNeighbors: 5,     // Lower = more detections (more false positives)
    minSize: new OpenCvSharp.Size(80, 80)  // Minimum face size to detect
);
```

---

## 📋 Requirements

- **OS:** Windows only (WinForms + OpenCvSharp Windows runtime)
- **Camera:** Any USB or built-in webcam supported by OpenCV

---

