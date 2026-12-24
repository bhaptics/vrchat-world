using NUnit.Framework;

namespace bHaptics.VRChatWorld
{
    // The bodies have the shape of the server's answers, with made-up events.
    public class HapticAppEventsTests
    {
        [Test]
        public void Parse_GivesTheEventNames()
        {
            const string body = "{\"status\":true,\"message\":["
                + "{\"key\":\"hit\",\"durationMillis\":300,\"description\":\"\",\"isAudio\":true,\"positions\":[],\"updateTime\":1700000000000},"
                + "{\"key\":\"heal\",\"durationMillis\":1200,\"description\":\"A potion\",\"isAudio\":false,\"positions\":[],\"updateTime\":1700000000001}"
                + "],\"errorMessage\":null,\"timestamp\":1700000000002,\"code\":200}";

            HapticAppEventsResult result = HapticAppEvents.Parse(200, body);

            Assert.AreEqual(HapticAppEventsStatus.Ok, result.status);
            CollectionAssert.AreEqual(new[] { "hit", "heal" }, result.eventNames);
        }

        [Test]
        public void Parse_GivesNoEvents_ForAnAppWithoutAny()
        {
            HapticAppEventsResult result = HapticAppEvents.Parse(200, "{\"status\":true,\"message\":[],\"errorMessage\":null,\"timestamp\":1700000000002,\"code\":200}");

            Assert.AreEqual(HapticAppEventsStatus.Ok, result.status);
            Assert.IsEmpty(result.eventNames);
        }

        [Test]
        public void Parse_TellsAnUnknownAppId()
        {
            HapticAppEventsResult result = HapticAppEvents.Parse(404, "{\"status\":false,\"message\":null,\"errorMessage\":\"No workspace\",\"timestamp\":1700000000002,\"code\":404}");

            Assert.AreEqual(HapticAppEventsStatus.AppNotFound, result.status);
            Assert.IsEmpty(result.eventNames);
        }

        [Test]
        public void Parse_TellsAWrongApiKey()
        {
            HapticAppEventsResult result = HapticAppEvents.Parse(400, "{\"status\":false,\"message\":null,\"errorMessage\":\"Invalid API key\",\"timestamp\":1700000000002,\"code\":400}");

            Assert.AreEqual(HapticAppEventsStatus.InvalidApiKey, result.status);
        }

        // The server answers 404 to a wrong path too: that is not an unknown app.
        [Test]
        public void Parse_Fails_OnAnotherError_WithTheServersMessage()
        {
            HapticAppEventsResult result = HapticAppEvents.Parse(404, "{\"status\":false,\"message\":null,\"errorMessage\":\"No static resource api/v1/gone.\",\"timestamp\":1700000000002,\"code\":404}");

            Assert.AreEqual(HapticAppEventsStatus.Failed, result.status);
            Assert.AreEqual("HTTP 404, No static resource api/v1/gone.", result.detail);
        }

        // An empty list here would replace the stored event names.
        [Test]
        public void Parse_Fails_WhenTheEventsAreMissing()
        {
            HapticAppEventsResult result = HapticAppEvents.Parse(200, "{\"status\":true,\"errorMessage\":null,\"timestamp\":1700000000002,\"code\":200}");

            Assert.AreEqual(HapticAppEventsStatus.Failed, result.status);
            Assert.AreEqual("HTTP 200", result.detail);
        }

        [TestCase("<html><body>Bad Gateway</body></html>")]
        [TestCase("")]
        [TestCase("[]")]
        public void Parse_Fails_WhenTheBodyIsNotTheServersAnswer(string body)
        {
            HapticAppEventsResult result = HapticAppEvents.Parse(502, body);

            Assert.AreEqual(HapticAppEventsStatus.Failed, result.status);
            Assert.AreEqual("HTTP 502", result.detail);
        }
    }
}
