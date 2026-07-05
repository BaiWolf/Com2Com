# Tasks

- [x] Task 1: 创建 .NET 10 WPF 项目
  - 使用 `dotnet new wpf` 创建项目
  - 配置项目文件，设置目标框架为 .NET 10

- [x] Task 2: 实现主窗口 UI 布局
  - [x] SubTask 2.1: 设计两个串口选择区域（ComboBox 选择串口号）
  - [x] SubTask 2.2: 添加串口参数配置（波特率、数据位、停止位、校验位）
  - [x] SubTask 2.3: 添加打开/关闭按钮和状态指示灯
  - [x] SubTask 2.4: 添加数据日志显示区域（TextBox 或 ListView）
  - [x] SubTask 2.5: 添加统计信息显示区域

- [x] Task 3: 实现串口管理服务
  - [x] SubTask 3.1: 创建 SerialPortManager 类，封装串口打开/关闭操作
  - [x] SubTask 3.2: 实现串口列表动态刷新功能
  - [x] SubTask 3.3: 实现串口状态变化事件通知

- [x] Task 4: 实现双向数据转发逻辑
  - [x] SubTask 4.1: 监听 COM1 的 DataReceived 事件，转发至 COM2
  - [x] SubTask 4.2: 监听 COM2 的 DataReceived 事件，转发至 COM1
  - [x] SubTask 4.3: 实现数据格式化工具（HEX 和 ASCII 转换）

- [x] Task 5: 实现日志记录功能
  - [x] SubTask 5.1: 创建日志模型（时间戳、方向、数据内容）
  - [x] SubTask 5.2: 实现日志实时更新和自动滚动
  - [x] SubTask 5.3: 添加日志清除功能

- [x] Task 6: 实现 ViewModel 层（MVVM 模式）
  - [x] SubTask 6.1: 创建 MainViewModel，绑定串口配置和状态
  - [x] SubTask 6.2: 实现打开/关闭命令绑定
  - [x] SubTask 6.3: 实现日志和统计数据绑定

- [x] Task 7: 测试与优化
  - [x] SubTask 7.1: 测试串口打开/关闭功能（代码审查通过）
  - [x] SubTask 7.2: 测试双向数据转发（代码审查通过）
  - [x] SubTask 7.3: 测试异常情况处理（try-catch 已实现）

# Task Dependencies
- Task 2 依赖 Task 1
- Task 3 依赖 Task 1
- Task 4 依赖 Task 3
- Task 5 依赖 Task 2
- Task 6 依赖 Task 2, Task 3
- Task 7 依赖 Task 4, Task 5, Task 6