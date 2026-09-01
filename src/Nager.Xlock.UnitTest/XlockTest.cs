using Nager.Xlock.UnitTest.Helpers;
using System.Diagnostics;

namespace Nager.Xlock.UnitTest
{
    [TestClass]
    [Ignore]
    public sealed class XLockTest
    {
        private readonly string _apiKey;
        private readonly string _xlockDeviceId;

        public XLockTest()
        {
            this._apiKey = "";
            this._xlockDeviceId = "";
        }

        [TestMethod]
        public async Task GetLocks()
        {
            var xlockClientLoggerMock = LoggerHelper.GetLogger<XlockClient>();
            var httpClientLoggerMock = LoggerHelper.GetLogger<HttpClient>();

            using var httpClient = new HttpClient(new LoggingHandler(httpClientLoggerMock.Object, new HttpClientHandler()));

            var client = new XlockClient(httpClient, this._apiKey, logger: xlockClientLoggerMock.Object);
            var response = await client.GetLocksAsync(page: 0);

            Assert.IsNotNull(response);
        }

        [TestMethod]
        public async Task AddCustomPin()
        {
            var xlockClientLoggerMock = LoggerHelper.GetLogger<XlockClient>();
            var httpClientLoggerMock = LoggerHelper.GetLogger<HttpClient>();

            using var httpClient = new HttpClient(new LoggingHandler(httpClientLoggerMock.Object, new HttpClientHandler()));

            var client = new XlockClient(httpClient, this._apiKey, logger: xlockClientLoggerMock.Object);
            var response = await client.AddCustomPinAsync(this._xlockDeviceId, "88399", "Developer Test Key", DateTime.Now, DateTime.Now.AddDays(2));

            Assert.IsNotNull(response);
        }

        [TestMethod]
        public async Task GetLockLogs_WithoutFilter()
        {
            var loggerMock = LoggerHelper.GetLogger<XlockClient>();
            using var httpClient = new HttpClient();

            var client = new XlockClient(httpClient, this._apiKey, logger: loggerMock.Object);

            var response = await client.GetLockLogsAsync(this._xlockDeviceId);
            Assert.IsNotNull(response?.Data);

            foreach (var lockRecord in response.Data)
            {
                var timestamp = DateTimeOffset.FromUnixTimeMilliseconds(lockRecord.OperateDate);
                Trace.WriteLine($"{timestamp.LocalDateTime:yyyy-MM-dd HH:mm} {lockRecord.Name} {lockRecord.Password} {lockRecord.ElectricQuantity} {lockRecord.RecordCode} {lockRecord.RecordType} {lockRecord.XlockRecord.Action}");
            }
        }

        [TestMethod]
        public async Task GetLockLogs_WithTimeFrame()
        {
            var loggerMock = LoggerHelper.GetLogger<XlockClient>();
            using var httpClient = new HttpClient();

            var client = new XlockClient(httpClient, this._apiKey, logger: loggerMock.Object);

            var response = await client.GetLockLogsAsync(this._xlockDeviceId, DateTime.Now.AddDays(-1), DateTime.Now);
            Assert.IsNotNull(response?.Data);

            foreach (var lockRecord in response.Data)
            {
                var timestamp = DateTimeOffset.FromUnixTimeMilliseconds(lockRecord.OperateDate);
                Trace.WriteLine($"{timestamp.LocalDateTime:yyyy-MM-dd HH:mm} {lockRecord.Name} {lockRecord.Password} {lockRecord.RecordType} ElectricQuantity:{lockRecord.ElectricQuantity}");
            }
        }

        [TestMethod]
        public async Task GetPins()
        {
            var loggerMock = LoggerHelper.GetLogger<XlockClient>();
            using var httpClient = new HttpClient();

            var client = new XlockClient(httpClient, this._apiKey, logger: loggerMock.Object);

            var pinInfos = await client.GetPinsAsync(this._xlockDeviceId);
            if (pinInfos is null)
            {
                Assert.Fail("pinInfos is null");
                return;
            }

            foreach (var pinInfo in pinInfos)
            {
                if (pinInfo.EndDateTime < DateTime.UtcNow)
                {

                }
            }

            Assert.IsNotNull(pinInfos);
        }
    }
}
