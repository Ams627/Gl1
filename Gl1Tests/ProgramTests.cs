namespace Gl1.Tests
{
    [TestClass]
    public class ProgramTests
    {
        [TestMethod]
        public void GetIntTest()
        {
            var result = Program.GetInt();
            Assert.AreEqual(10, result);
        }
    }
}