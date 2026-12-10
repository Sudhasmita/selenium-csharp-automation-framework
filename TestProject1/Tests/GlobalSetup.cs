using NUnit.Framework;
using TestProject1.Utilities;

namespace TestProject1.Tests
{
    [SetUpFixture]
    public class GlobalSetup
    {
        [OneTimeTearDown]
        public void AfterAll() => ReportManager.Flush();
    }
}