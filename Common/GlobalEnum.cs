/// <summary>Modbus通讯类型</summary>
public enum ModbusType
{
    Tcp,
    Rtu
}

/// <summary>IO点位类型</summary>
public enum IoType
{
    DI, // 02功能码 输入
    DO  // 01功能码 输出线圈
}

/// <summary>日志分级</summary>
public enum LogLevel
{
    Debug,
    Info,
    Warn,
    Error
}