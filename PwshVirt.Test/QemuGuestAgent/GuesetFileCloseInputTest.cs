namespace PwshVirt.Test;

#pragma warning disable CA1515
[TestClass]
public class GuesetFileCloseInputTest
{
    [TestMethod]
    public void ToJson()
    {
        var m = new AgentCommandInput("action")
        {
            Arguments = new GuesetFileCloseInput(1)
        };
        var json = m.ToJson();
        Assert.IsNotNull(json);
        Assert.AreEqual(/*lang=json,strict*/ "{\"execute\":\"action\",\"arguments\":{\"handle\":1}}", json);
    }
}
#pragma warning restore CA1515
