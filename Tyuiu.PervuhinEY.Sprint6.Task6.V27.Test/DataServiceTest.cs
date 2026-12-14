using Tyuiu.PervuhinEY.Sprint6.Task6.V27.Lib;

namespace Tyuiu.PervuhinEY.Sprint6.Task6.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            string tempPath = Path.GetTempFileName();
            string testText = "UPPfdzU ulzPXa UpGwjzkBH xvfswpk\n" +
                              "BYiySs S OHcr NsMnNzS Y KgepHrKCHa\n" +
                              "BXGdYDF brIBPtX vatYxkk gLertvwzs\n" +
                              "KyiidnDo FVUh XNQBU sMLuPzlvneiTo\n" +
                              "XIpph QN hZznJL bwk Rz tfouGdncX1J";

            File.WriteAllText(tempPath, testText);

            string expected = "UpGwjzkBH OHcr KgepHrKCHa FVUh";
            string actual = ds.CollectTextFromFile(tempPath);

            Assert.AreEqual(expected, actual);
            File.Delete(tempPath);
        }
    }
}
