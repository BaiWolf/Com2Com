# 串口转发软件 Spec

## Why
需要一个简单易用的串口数据转发工具，用于在两个串口设备之间实时双向转发数据，方便调试和测试串口通信设备。

## What Changes
- 创建全新的 .NET 10 + WPF 项目
- 实现串口选择、打开/关闭功能
- 实现双向串口数据转发（COM1 ↔ COM2）
- 提供实时日志显示和状态监控

## Impact
- Affected specs: 新项目，无现有规范影响
- Affected code: 全新代码库

## ADDED Requirements

### Requirement: 串口选择与配置
系统 SHALL 提供两个串口选择区域，用户可手动选择串口号。

#### Scenario: 用户选择串口
- **WHEN** 用户打开应用
- **THEN** 系统显示可用串口列表供用户选择

#### Scenario: 串口参数配置
- **WHEN** 用户选择串口号后
- **THEN** 可配置波特率、数据位、停止位、校验位等参数（默认值：9600, 8, None, One）

### Requirement: 串口连接管理
系统 SHALL 支持独立打开/关闭每个串口。

#### Scenario: 打开串口
- **WHEN** 用户点击"打开"按钮
- **THEN** 系统打开对应串口并更新状态为"已连接"

#### Scenario: 关闭串口
- **WHEN** 用户点击"关闭"按钮
- **THEN** 系统关闭对应串口并更新状态为"已断开"

### Requirement: 双向数据转发
系统 SHALL 实现两个串口之间的实时双向数据转发。

#### Scenario: COM1 收到数据转发到 COM2
- **WHEN** COM1 收到数据且两个串口均已打开
- **THEN** 系立即将数据转发至 COM2

#### Scenario: COM2 收到数据转发到 COM1
- **WHEN** COM2 收到数据且两个串口均已打开
- **THEN** 系立即将数据转发至 COM1

### Requirement: 日志显示
系统 SHALL 实时显示收发数据的日志。

#### Scenario: 数据日志
- **WHEN** 任意串口收发数据
- **THEN** 系统在日志区域显示时间戳、方向、数据内容（HEX 和 ASCII 格式）

### Requirement: 统计信息
系统 SHALL 显示数据收发统计。

#### Scenario: 显示统计
- **WHEN** 数据传输进行中
- **THEN** 实时更新收发字节数统计

## Non-Functional Requirements
- 支持 Windows 10 及以上操作系统
- 响应时间：数据转发延迟 < 10ms
- 稳定性：长时间运行无内存泄漏