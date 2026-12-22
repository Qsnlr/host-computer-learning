using System;                          
namespace W2Devices;
public class PlcDevice : Device//声明继承
{
    public string CpuModel { get; }

    //构造函数：base(...) 会先调用父类 Device 的构造函数
    public PlcDevice(string name, string address, string cpuModel) : base(name, address)
    {
        CpuModel = cpuModel;
    }

    public void ShowPlcInfo()//显示 PLC 特有信息
    {
        Console.WriteLine($"[{Name}] PLC 型号：{CpuModel}");
    }

    public void ReadInputs()//模拟读取输入点，需要先连接
    {
        if (!IsConnected)
        {
            Console.WriteLine($"[{Name}] 尚未连接，无法读取输入。");
            return;
        }

        Console.WriteLine($"[{Name}] 正在读取输入点（模拟）。");
    }
}