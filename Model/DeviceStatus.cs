using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KJF_Xiaoman2.Model
{

public class DeviceStatus : INotifyPropertyChanged
{
    private ushort _runStatusReg;
    private string _runStatusText = string.Empty;
    private ushort _errorCode;
    private string _errorMsg = string.Empty;
    private double _servoTemp;
    private bool _isEStop;

    public ushort RunStatusReg
    {
        get => _runStatusReg;
        set { _runStatusReg = value; OnPropertyChanged(); }
    }
    public string RunStatusText
    {
        get => _runStatusText;
        set { _runStatusText = value; OnPropertyChanged(); }
    }
    public ushort ErrorCode
    {
        get => _errorCode;
        set { _errorCode = value; OnPropertyChanged(); }
    }
    public string ErrorMsg
    {
        get => _errorMsg;
        set { _errorMsg = value; OnPropertyChanged(); }
    }
    public double ServoTemp
    {
        get => _servoTemp;
        set { _servoTemp = value; OnPropertyChanged(); }
    }
    public bool IsEStop
    {
        get => _isEStop;
        set { _isEStop = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string prop = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}
}