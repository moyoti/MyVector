# Vector Vision App

在 Vector 机器人上实现视觉识别功能的 C# 应用程序。

## 功能

- **人脸识别**：识别家庭成员并打招呼
- **物体检测**：检测光立方（Light Cube）和标记
- **文字识别**：通过 Azure Vision API 识别印刷文字
- **语音反馈**：通过 Vector 内置 TTS 播报识别结果

## 前置要求

- Vector 1.0 或 2.0 机器人
- Wire Pod 服务器（[安装指南](https://github.com/kercre123/wire-pod)）
- .NET 6.0+ SDK
- Azure Vision API 订阅（可选，用于文字识别）

## 快速开始

### 1. 配置 Wire Pod

参考 [Wire Pod 安装指南](https://github.com/kercre123/wire-pod#setup) 配置 Vector 机器人。

### 2. 克隆代码

```bash
git clone <repository-url>
cd VectorVisionApp
```

### 3. 配置

编辑 `src/VectorVisionApp/appsettings.json`：

```json
{
  "Vector": {
    "IpAddress": "192.168.1.x",
    "SerialNumber": "00x00000x",
    "Name": "Vector",
    "EscalatedPermissions": true
  },
  "Ocr": {
    "Provider": "AzureVision",
    "AzureVisionKey": "your-key",
    "AzureVisionEndpoint": "https://xxx.cognitiveservices.azure.com/"
  },
  "Voice": {
    "Volume": 1.0,
    "Speed": 1.0
  }
}
```

### 4. 构建和运行

```bash
dotnet build VectorVisionApp.slnx
dotnet run --project src/VectorVisionApp/VectorVisionApp.csproj
```

### 5. 运行测试

```bash
dotnet test VectorVisionApp.slnx
```

## 使用方法

### 命令行选项

```bash
# 运行所有识别模式（默认）
dotnet run -- --mode=all

# 仅人脸识别
dotnet run -- --mode=face

# 仅物体检测
dotnet run -- --mode=object

# 仅文字识别
dotnet run -- --mode=text
```

## 项目结构

```
VectorVisionApp/
├── src/VectorVisionApp/
│   ├── Services/           # 服务接口和实现
│   │   ├── IVectorService.cs
│   │   ├── VectorService.cs
│   │   ├── IFaceRecognitionService.cs
│   │   ├── FaceRecognitionService.cs
│   │   ├── IObjectDetectionService.cs
│   │   ├── ObjectDetectionService.cs
│   │   ├── ITextRecognitionService.cs
│   │   ├── TextRecognitionService.cs
│   │   ├── IVoiceFeedbackService.cs
│   │   └── VoiceFeedbackService.cs
│   ├── Models/             # 数据模型
│   │   ├── RecognitionResult.cs
│   │   └── AppConfig.cs
│   ├── Program.cs          # 入口点
│   ├── appsettings.json    # 配置文件
│   └── VectorVisionApp.csproj
├── tests/VectorVisionApp.Tests/
│   ├── FaceRecognitionServiceTests.cs
│   ├── ObjectDetectionServiceTests.cs
│   ├── TextRecognitionServiceTests.cs
│   ├── VoiceFeedbackServiceTests.cs
│   ├── VectorServiceTests.cs
│   ├── IntegrationTests.cs
│   ├── ErrorHandlingTests.cs
│   └── VectorVisionApp.Tests.csproj
├── .github/workflows/
│   └── ci.yml             # GitHub Actions CI
├── VectorVisionApp.slnx
├── .gitignore
└── README.md
```

## 服务说明

### VectorService
- 管理与 Vector 机器人的连接
- 处理连接/断开逻辑

### FaceRecognitionService
- 人脸检测和识别
- 人脸注册功能

### ObjectDetectionService
- 光立方检测
- 物体距离测量

### TextRecognitionService
- 摄像头图像捕获
- 调用外部 OCR API 进行文字识别

### VoiceFeedbackService
- 语音消息格式化
- 语音队列管理
- TTS 输出

## 故障排除

### Vector 连接失败
1. 确保 Vector 和电脑在同一 WiFi 网络
2. 检查 `appsettings.json` 中的 IP 地址和序列号
3. 确保 Wire Pod 服务正在运行

### 文字识别不工作
1. 检查 Azure Vision API 密钥是否正确
2. 确保网络可以访问 Azure

### 测试失败
```bash
dotnet test VectorVisionApp.slnx --verbosity detailed
```

## 许可证

Apache-2.0
