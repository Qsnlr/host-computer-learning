using System;                          
namespace W2Devices;
public class PlcDevice : Device//声明继承
{
    public string CpuModel { get; }

    //构造函数：base(...) 会先调用父类 Device 的构造函数,冒号表示 PlcDevice 继承自 Device
    public PlcDevice(string name, string address, string cpuModel) : base(name, address)
    {
        CpuModel = cpuModel;  // 保存 PLC 自己新增的数据
    }

    public override void ShowInfo()
    {
        base.ShowInfo(); // 先调用父类版本，显示名称、地址、连接状态
        Console.WriteLine($"[{Name}] 设备类型：PLC，CPU 型号：{CpuModel}");
    }

    public void ReadInputs()//模拟读取输入点，需要先连接
    {
        if (!IsConnected) // IsConnected 继承自 Device，可以直接读取
        {
            Console.WriteLine($"[{Name}] 尚未连接，无法读取输入。");
            return;
        }

        Console.WriteLine($"[{Name}] 正在读取输入点（模拟）。");
    }
}