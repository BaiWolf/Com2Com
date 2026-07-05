# Com2Com - Serial Port Forwarder

一款基于 .NET 10 + WPF 开发的串口数据双向转发工具，用于在两个串口设备之间实时转发数据，方便调试和测试串口通信设备。

## 功能特性

- **双向数据转发**：COM1 收到数据自动转发到 COM2，COM2 收到数据自动转发到 COM1
- **串口参数配置**：支持自定义波特率、数据位、校验位、停止位
- **实时日志**：显示时间戳、数据方向、HEX 格式数据，支持多条合并显示
- **日志管理**：支持保存日志到文件、清空日志、Ctrl+C 复制选中行
- **收发统计**：实时显示各串口收发字节数
- **中英文界面**：根据系统语言自动切换中文/英文
- **深色/浅色主题**：跟随 Windows 系统主题自动适配（Fluent Design）
- **版本管理**：版本号集中管理，标题栏自动显示

## 环境要求

- Windows 10 及以上
- .NET 10 SDK

## 编译运行

```bash
dotnet build Com2Com/Com2Com.csproj
dotnet run --project Com2Com/Com2Com.csproj
```

## 使用说明

1. 在左右两个面板中分别选择串口号
2. 根据需要调整波特率、数据位、校验位、停止位（默认 9600, 8, None, One）
3. 点击"打开串口"连接设备
4. 数据将自动双向转发，日志区域实时显示转发数据
5. 点击"保存日志"导出日志文件，支持 TXT 和 CSV 格式

## 项目结构

```
Com2Com/
├── Models/
│   ├── SerialPortConfig.cs    # 串口配置模型
│   └── LogEntry.cs            # 日志条目模型
├── Services/
│   ├── SerialPortManager.cs   # 串口管理服务
│   └── LocaleManager.cs       # 语言检测管理
├── ViewModels/
│   └── MainViewModel.cs       # 主视图模型 (MVVM)
├── Resources/
│   ├── Strings.resx           # 英文资源文件
│   ├── Strings.zh-CN.resx     # 中文资源文件
│   └── Strings.Designer.cs    # 资源访问类
├── MainWindow.xaml             # 主窗口 UI
├── MainWindow.xaml.cs          # 窗口代码后台
├── App.xaml                    # 应用配置（Fluent 主题）
└── App.xaml.cs                 # 应用启动逻辑
```
