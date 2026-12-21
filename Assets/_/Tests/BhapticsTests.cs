using System.Globalization;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace bHaptics.VRChatWorld
{
    public class BhapticsTests
    {
        private CultureInfo culture;

        // A culture that writes 0,5: the commands must not follow it.
        [SetUp]
        public void UseACommaCulture()
        {
            culture = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        }

        [TearDown]
        public void RestoreTheCulture()
        {
            CultureInfo.CurrentCulture = culture;
        }

        [Test]
        public void PlayParam_WritesDecimalPoints_InACommaCulture()
        {
            LogAssert.Expect(LogType.Log, "[bLog] PlayParam hit 0.5 1.5 180.5 -0.25");

            Bhaptics.PlayParam("hit", 0.5f, 1.5f, 180.5f, -0.25f);
        }

        [Test]
        public void PlayLoop_WritesDecimalPoints_InACommaCulture()
        {
            LogAssert.Expect(LogType.Log, "[bLog] PlayLoop hit 0.5 1.5 180.5 -0.25 500 3");

            Bhaptics.PlayLoop("hit", 0.5f, 1.5f, 180.5f, -0.25f, 500, 3);
        }
    }
}
