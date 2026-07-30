using KJF_Xiaoman2.Common;
using KJF_Xiaoman2.Model;
using NModbus;
using System;
using System.IO.Ports;
using System.Linq;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace KJF_Xiaoman2.ModbusCore
{
    public class ModbusHelper
    {
        public ModbusDeviceCfg Config { get; }
        private IModbusMaster _master;
        public bool IsConnected { get; private set; }
        private CancellationTokenSource _heartBeatCts;
        private Task _heartBeatTask;

        public event Action OnDisconnected;
        public event Action OnReconnected;

        public ModbusHelper(ModbusDeviceCfg cfg)
        {
            Config = cfg;
        }

        #region 连接管理
        public bool Connect()
        {
            try
            {
                Disconnect();
                var factory = new NModbus.ModbusFactory();
                if (Config.ModbusType == ModbusType.Tcp)
                {
                    var tcpClient = new TcpClient(Config.Ip, Config.Port)
                    {
                        ReceiveTimeout = Config.TimeoutMs
                    };
                    _master = factory.CreateMaster(tcpClient);
                    LogHelper.Log(LogHelper.LogLevel.Info,$"[{Config.DeviceName}] TCP连接成功 {Config.Ip}:{Config.Port}");
                }
                else
                {
                    //// 创建 SerialPort 资源
                    //var sp = new SerialPort(Config.ComPort, Config.BaudRate)
                    //{
                    //    ReadTimeout = Config.TimeoutMs,
                    //    WriteTimeout = Config.TimeoutMs
                    //};
                    //sp.Open();
                    //// 适配 NModbus 的串口主站创建方式
                    //var rtuTransport = factory.CreateRtuTransport(sp);
                    //_master = factory.CreateMaster(rtuTransport);
                    //LogHelper.Log(LogHelper.LogLevel.Info, $"[{Config.DeviceName}] 串口打开成功 {Config.ComPort}");
                }
                IsConnected = true;
                StartHeartBeat();
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogHelper.LogLevel.Error, $"[{ex}{Config.DeviceName}] 设备连接失败");
                IsConnected = false;
                return false;
            }
        }

        public void Disconnect()
        {
            StopHeartBeat();
            _master?.Dispose();
            _master = null;
            if (IsConnected) LogHelper.Log(LogHelper.LogLevel.Info,$"[{Config.DeviceName}] 通讯断开");
            IsConnected = false;
        }
        #endregion

        #region 心跳检测 + 自动重连
        private void StartHeartBeat()
        {
            _heartBeatCts = new CancellationTokenSource();
            _heartBeatTask = Task.Run(async () =>
            {
                while (!_heartBeatCts.Token.IsCancellationRequested)
                {
                    try
                    {
                        if (!IsConnected)
                        {
                            await AutoReconnect();
                            await Task.Delay(500, _heartBeatCts.Token);
                            continue;
                        }
                        // 心跳寄存器读取检测在线
                        ReadHoldRegisters(Config.HeartBeatRegAddr, 1);
                        LogHelper.Log(LogHelper.LogLevel.Debug,$"[{Config.DeviceName}] 心跳正常");
                    }
                    catch
                    {
                        LogHelper.Log(LogHelper.LogLevel.Error,$"[{Config.DeviceName}] 心跳丢失，通讯断线");
                        IsConnected = false;
                        OnDisconnected?.Invoke();
                    }
                    await Task.Delay(Config.HeartBeatIntervalMs, _heartBeatCts.Token);
                }
            }, _heartBeatCts.Token);
        }

        private void StopHeartBeat()
        {
            _heartBeatCts?.Cancel();
            _heartBeatTask?.Wait(100);
            _heartBeatCts?.Dispose();
        }

        private async Task AutoReconnect()
        {
            LogHelper.Log(LogHelper.LogLevel.Info,$"[{Config.DeviceName}] 开始自动重连");
            while (!IsConnected)
            {
                bool connectOk = Connect();
                if (connectOk)
                {
                    LogHelper.Log(LogHelper.LogLevel.Info,$"[{Config.DeviceName}] 重连成功");
                    OnReconnected?.Invoke();
                    break;
                }
                await Task.Delay(2000);
            }
        }
        #endregion

        #region 通用读取接口
        public bool[] ReadCoils(ushort startAddr, ushort count)
        {
            CheckConnect();
            var res = _master.ReadCoils(Config.SlaveId, startAddr, count);
            LogHelper.Log(LogHelper.LogLevel.Debug,$"[{Config.DeviceName}] 读线圈 addr:{startAddr} cnt:{count}");
            return res;
        }

        public bool[] ReadDiscreteInputs(ushort startAddr, ushort count)
        {
            CheckConnect();
            //var res = _master.ReadDiscreteInputs(Config.SlaveId, startAddr, count);
            var res = new bool[1];
            LogHelper.Log(LogHelper.LogLevel.Debug, $"[{Config.DeviceName}] 读DI addr:{startAddr} cnt:{count}");
            return res;
        }

        public ushort[] ReadHoldRegisters(ushort startAddr, ushort count)
        {
            CheckConnect();
            var res = _master.ReadHoldingRegisters(Config.SlaveId, startAddr, count);
            LogHelper.Log(LogHelper.LogLevel.Debug, $"[{Config.DeviceName}] 读保持寄存器 addr:{startAddr} cnt:{count}");
            return res;
        }

        public ushort[] ReadInputRegisters(ushort startAddr, ushort count)
        {
            CheckConnect();
            var res = _master.ReadInputRegisters(Config.SlaveId, startAddr, count);
            LogHelper.Log(LogHelper.LogLevel.Debug, $"[{Config.DeviceName}] 读输入寄存器 addr:{startAddr} cnt:{count}");
            return res;
        }
        #endregion

        #region 通用写入接口
        public void WriteSingleCoil(ushort addr, bool value)
        {
            CheckConnect();
            _master.WriteSingleCoil(Config.SlaveId, addr, value);
            LogHelper.Log(LogHelper.LogLevel.Debug,$"[{Config.DeviceName}] 写线圈 addr:{addr} val:{value}");
        }

        public void WriteSingleRegister(ushort addr, ushort value)
        {
            CheckConnect();
            _master.WriteSingleRegister(Config.SlaveId, addr, value);
            LogHelper.Log(LogHelper.LogLevel.Debug,$"[{Config.DeviceName}] 写寄存器 addr:{addr} val:{value}");
        }

        public void WriteMultiRegisters(ushort startAddr, ushort[] values)
        {
            CheckConnect();
            _master.WriteMultipleRegisters(Config.SlaveId, startAddr, values);
            LogHelper.Log(LogHelper.LogLevel.Debug,$"[{Config.DeviceName}] 批量写寄存器 addr:{startAddr}");
        }
        #endregion

        #region 工具方法
        private void CheckConnect()
        {
            if (!IsConnected) throw new Exception($"设备 {Config.DeviceName} 未建立通讯连接");
        }

        /// <summary>两个寄存器拼接float</summary>
        public float RegToFloat(ushort reg1, ushort reg2)
        {
            byte[] buf = BitConverter.GetBytes((short)reg1).Concat(BitConverter.GetBytes((short)reg2)).ToArray();
            return BitConverter.ToSingle(buf, 0);
        }
        #endregion
    }
}