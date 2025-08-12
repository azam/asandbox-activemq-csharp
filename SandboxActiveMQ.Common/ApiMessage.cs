namespace SandboxActiveMQ.Common;

public class ApiMessage(string name, long num)
{
    public string Name { get; set; } = name;
    public long Num { get; set; } = num;
}