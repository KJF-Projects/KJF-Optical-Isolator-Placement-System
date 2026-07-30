using KJF_Xiaoman2.Common;
using KJF_Xiaoman2.Model;
using KJF_Xiaoman2.ModbusCore;
using KJF_Xiaoman2.Service;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KJF_Xiaoman2.ViewModel
{
    public class MotionIOViewModel : INotifyPropertyChanged
    {
        private readonly DevicePollService _pollService;
        public ObservableCollection<IoPoint> IoPoints => _pollService.IoPoints;
        public ModbusHelper Modbus { get; }

        public MotionIOViewModel(ModbusHelper modbus, DevicePollService pollService)
        {
            Modbus = modbus;
            _pollService = pollService;
            InitIoPointList();
            _pollService.OnIoRefreshComplete += () => OnPropertyChanged(nameof(IoPoints));
        }

        private void InitIoPointList()
        {
            IoPoints.Add(new IoPoint { PointName = "急停", Address = 0, IoType = IoType.DI, IsReverse = true });
            IoPoints.Add(new IoPoint { PointName = "物料到位", Address = 1, IoType = IoType.DI });
            IoPoints.Add(new IoPoint { PointName = "夹紧到位", Address = 2, IoType = IoType.DI });
            IoPoints.Add(new IoPoint { PointName = "夹紧输出", Address = 100, IoType = IoType.DO });
            IoPoints.Add(new IoPoint { PointName = "输送带启动", Address = 101, IoType = IoType.DO });
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}