using System;

namespace W2Devices;

public class Device : IDevice
{

   public string Name { get; }
    public string Address { get; }
    public bool IsConnected { get; private set; }

    public Device (string name,string address)
    {
        Name = name;
        Address = address;
        Console.WriteLine($"[{Name}]对象已创建。");
    }
    public void Connect()
    {
        if (IsConnected)
        {
            Console.WriteLine($"[{Name}] 已经连接，无需重复连接。");
            return;
        }

        IsConnected = true;
        Console.WriteLine($"[{Name}] 已连接。");
    }

    public void Disconnect()
    {
        if (!IsConnected)
        {
            Console.WriteLine($"[{Name}] 尚未连接，无需断开。");
            return;
        }

        IsConnected = false;
        Console.WriteLine($"[{Name}] 已断开。");
    }

    public virtual void ShowInfo()   // virtual 表示：允许子类用 override 重写这个方法
    {
        string status = IsConnected ? "已连接" : "未连接";
        Console.WriteLine($"[{Name}] 地址：{Address}，状态：{status}");
    }
}