namespace W2Devices;

public interface IDevice
{

    string Name { get; }
    string Address { get; }
    bool IsConnected { get; }

    void Connect();
    void Disconnect();
    void ShowInfo();
    // 接口里的方法是声明，不是空实现
    // 接口方法只有签名，最后用分号结束，没有 { } 方法体
    // 接口成员默认就是 public，不需要再写 public

}