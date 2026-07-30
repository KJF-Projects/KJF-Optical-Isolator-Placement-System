using KJF_Xiaoman2.Common;
using KJF_Xiaoman2.ModbusCore;
using KJF_Xiaoman2.Model;
using KJF_Xiaoman2.Service;
using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace KJF_Xiaoman2.ViewModel
{
    public class RunViewModel : INotifyPropertyChanged
    {
        private readonly ModbusHelper _modbus;
        private readonly DevicePollService _pollService;
        public DeviceStatus DeviceStatus => _pollService.CurrentDeviceStatus;

        #region 按钮可用状态控制
        public bool IsOperationEnable
        {
            get
            {
                if (DeviceStatus.IsEStop || DeviceStatus.ErrorCode != 0 || !_modbus.IsConnected)
                    return false;
                return true;
            }
        }

        public bool IsAutoMode
        {
            get => DeviceStatus.RunStatusReg == 1;
            set
            {
                if (value && IsOperationEnable)
                    _modbus.WriteSingleRegister(10, 1);
            }
        }

        public bool IsManualMode
        {
            get => DeviceStatus.RunStatusReg == 2;
            set
            {
                if (value && IsOperationEnable)
                    _modbus.WriteSingleRegister(10, 2);
            }
        }
        #endregion

        #region 操作按钮命令
        public ICommand StartAutoCmd { get; }
        public ICommand StopCmd { get; }
        public ICommand ClampCmd { get; }
        public ICommand ReleaseCmd { get; }
        public ICommand GlobalResetCmd { get; }

        public RunViewModel(ModbusHelper modbus, DevicePollService pollService)
        {
            _modbus = modbus;
            _pollService = pollService;

            // 绑定按钮指令
            StartAutoCmd = new RelayCommand(ExecuteStartAuto, () => IsOperationEnable && IsAutoMode);
            StopCmd = new RelayCommand(ExecuteStop, () => IsOperationEnable);
            ClampCmd = new RelayCommand(ExecuteClamp, () => IsOperationEnable && IsManualMode);
            ReleaseCmd = new RelayCommand(ExecuteRelease, () => IsOperationEnable && IsManualMode);
            GlobalResetCmd = new RelayCommand(ExecuteGlobalReset);

            // 轮询刷新后更新按钮状态
            _pollService.OnStatusRefreshComplete += RefreshButtonState;
        }

        private void RefreshButtonState()
        {
            (StartAutoCmd as RelayCommand)?.RaiseCanExecuteChanged();
            (ClampCmd as RelayCommand)?.RaiseCanExecuteChanged();
            OnPropertyChanged(nameof(IsOperationEnable));
            OnPropertyChanged(nameof(IsAutoMode));
            OnPropertyChanged(nameof(IsManualMode));
        }
        #endregion

        #region 按钮执行逻辑
        private void ExecuteStartAuto()
        {
            _modbus.WriteSingleCoil(100, true);
            Task.Delay(200).ContinueWith(t => _modbus.WriteSingleCoil(100, false));
            LogHelper.Log(LogHelper.LogLevel.Info, "自动分选启动脉冲下发");
        }

        private void ExecuteStop()
        {
            _modbus.WriteSingleCoil(101, true);
            Task.Delay(200).ContinueWith(t => _modbus.WriteSingleCoil(101, false));
            LogHelper.Log(LogHelper.LogLevel.Info, "设备停止脉冲下发");
        }

        private void ExecuteClamp() => _modbus.WriteSingleCoil(102, true);
        private void ExecuteRelease() => _modbus.WriteSingleCoil(102, false);
        #endregion

        #region 整机复位逻辑（故障复位+急停复位+清空输出）
        private void ExecuteGlobalReset()
        {
            try
            {
                LogHelper.Log(LogHelper.LogLevel.Info, "执行整机复位操作");
                // 1.故障复位寄存器脉冲
                _modbus.WriteSingleRegister(20, 1);
                Thread.Sleep(300);
                _modbus.WriteSingleRegister(20, 0);

                // 2.急停复位线圈
                _modbus.WriteSingleCoil(105, true);
                Thread.Sleep(200);
                _modbus.WriteSingleCoil(105, false);

                // 3.清空全部DO输出
                var doList = _pollService.IoPoints.Where(p => p.IoType == IoType.DO).ToList();
                foreach (var pt in doList)
                {
                    _modbus.WriteSingleCoil(pt.Address, false);
                }

                // 4.切回空闲模式
                _modbus.WriteSingleRegister(10, 0);
                LogHelper.Log(LogHelper.LogLevel.Info, "整机复位完成");
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogHelper.LogLevel.Error, "复位操作失败{ex}");
            }
        }
        #endregion

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}