using KJF_Xiaoman2.Common;
using KJF_Xiaoman2.ModbusCore;
using KJF_Xiaoman2.Model;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KJF_Xiaoman2.Service
{
    public class DevicePollService
    {
        private readonly ModbusHelper _modbus;
        private CancellationTokenSource _ioCts;
        private CancellationTokenSource _statusCts;
        private readonly int _ioPollInterval = 100;
        private readonly int _statusPollInterval = 500;

        public ObservableCollection<IoPoint> IoPoints { get; set; } = new ObservableCollection<IoPoint>();
        public DeviceStatus CurrentDeviceStatus { get; set; } = new DeviceStatus();
        public event Action OnIoRefreshComplete;
        public event Action OnStatusRefreshComplete;

        public DevicePollService(ModbusHelper modbus)
        {
            _modbus = modbus;
        }

        #region IO点位轮询刷新 DI/DO
        public void StartIoPoll()
        {
            _ioCts = new CancellationTokenSource();
            Task.Run(async () =>
            {
                while (!_ioCts.Token.IsCancellationRequested)
                {
                    try
                    {
                        if (!_modbus.IsConnected)
                        {
                            await Task.Delay(300);
                            continue;
                        }
                        RefreshAllIoData();
                        OnIoRefreshComplete?.Invoke();
                    }
                    catch (Exception ex)
                    {
                        LogHelper.Log(LogHelper.LogLevel.Error, "IO轮询刷新异常");
                    }
                    await Task.Delay(_ioPollInterval, _ioCts.Token);
                }
            }, _ioCts.Token);
        }

        private void RefreshAllIoData()
        {
            var diList = IoPoints.Where(p => p.IoType == IoType.DI).ToList();
            var doList = IoPoints.Where(p => p.IoType == IoType.DO).ToList();

            // 批量读取DI
            if (diList.Any())
            {
                ushort minAddr = diList.Min(x => x.Address);
                ushort count = (ushort)(diList.Max(x => x.Address) - minAddr + 1);
                bool[] diData = _modbus.ReadDiscreteInputs(minAddr, count);
                foreach (var pt in diList)
                {
                    bool raw = diData[pt.Address - minAddr];
                    pt.Value = pt.IsReverse ? !raw : raw;
                }
            }

            // 批量读取DO线圈
            if (doList.Any())
            {
                ushort minAddr = doList.Min(x => x.Address);
                ushort count = (ushort)(doList.Max(x => x.Address) - minAddr + 1);
                bool[] doData = _modbus.ReadCoils(minAddr, count);
                foreach (var pt in doList)
                {
                    bool raw = doData[pt.Address - minAddr];
                    pt.Value = pt.IsReverse ? !raw : raw;
                }
            }
        }

        public void StopIoPoll() => _ioCts?.Cancel();
        #endregion

        #region 设备状态寄存器轮询
        public void StartStatusPoll()
        {
            _statusCts = new CancellationTokenSource();
            Task.Run(async () =>
            {
                while (!_statusCts.Token.IsCancellationRequested)
                {
                    try
                    {
                        if (!_modbus.IsConnected)
                        {
                            await Task.Delay(300);
                            continue;
                        }
                        RefreshDeviceStatusData();
                        OnStatusRefreshComplete?.Invoke();
                    }
                    catch (Exception ex)
                    {
                        LogHelper.Log(LogHelper.LogLevel.Error, "设备状态轮询异常");
                    }
                    await Task.Delay(_statusPollInterval, _statusCts.Token);
                }
            }, _statusCts.Token);
        }

        private void RefreshDeviceStatusData()
        {
            ushort[] regs = _modbus.ReadHoldRegisters(0, 10);
            CurrentDeviceStatus.RunStatusReg = regs[0];
            CurrentDeviceStatus.RunStatusText = ParseRunStatus(regs[0]);
            CurrentDeviceStatus.ErrorCode = regs[1];
            CurrentDeviceStatus.ErrorMsg = ParseErrorText(regs[1]);
            CurrentDeviceStatus.ServoTemp = regs[2] / 10.0;
            // 急停DI映射
            var estopPoint = IoPoints.FirstOrDefault(p => p.PointName == "急停");
            CurrentDeviceStatus.IsEStop = estopPoint != null && estopPoint.Value;
        }

        private string ParseRunStatus(ushort val)
        {
            switch (val)
            {
                case 0:
                    return "空闲待机";
                case 1:
                    return "自动分选运行";
                case 2:
                    return "手动调试模式";
                case 3:
                    return "暂停";
                case 99:
                    return "故障停机";
                default:
                    return "未知状态";
            }
        }

        private string ParseErrorText(ushort code)
        {
            switch (code)
            {
                case 0:
                    return "无故障";
                case 1:
                    return "伺服过载报警";
                case 2:
                    return "硬限位触发";
                case 3:
                    return "通讯异常";
                default:
                    return $"未知故障码：{code}";
            }
        }

        public void StopStatusPoll() => _statusCts?.Cancel();
        #endregion

        public void StopAllPoll()
        {
            StopIoPoll();
            StopStatusPoll();
        }
    }
}