namespace PwshVirt.Test;

#pragma warning disable CA1515
[TestClass]
public class AgentCommandOutputTest
{
    [TestMethod]
    public void ConvertFrom()
    {
        var m = AgentCommandOutput<string>.ConvertFrom(/*lang=json,strict*/ "{\"return\":\"value\"}");
        Assert.IsNotNull(m);
        Assert.AreEqual("value", m.Return);
    }
}
#pragma warning restore CA1515
