using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace bHaptics.VRChatWorld
{
    public class BhapticsEventGeneratorTests
    {
        [TestCase("hit", "HIT")]
        [TestCase("hit-1", "HIT_1")]
        [TestCase("player.hit", "PLAYER_HIT")]
        [TestCase("hit me", "HIT_ME")]
        [TestCase("1shot", "_1SHOT")]
        [TestCase("class", "CLASS")]
        [TestCase("i", "I")]
        public void ToConstantName_GivesAnIdentifier(string eventName, string expected)
        {
            Assert.AreEqual(expected, BhapticsEventGenerator.ToConstantName(eventName));
        }

        [Test]
        public void BuildSource_WritesOneConstantPerEvent_Sorted()
        {
            string source = BhapticsEventGenerator.BuildSource(new[] { "shoot", "hit" });

            int hit = source.IndexOf("        public const string HIT = \"hit\";\n");
            int shoot = source.IndexOf("        public const string SHOOT = \"shoot\";\n");
            Assert.GreaterOrEqual(hit, 0);
            Assert.Greater(shoot, hit);
            StringAssert.Contains("namespace bHaptics.VRChatWorld\n", source);
            StringAssert.Contains("    public static class BhapticsEvent\n", source);
            StringAssert.DoesNotContain("\r", source);
        }

        [Test]
        public void BuildSource_IsTheSameForTheSameEvents()
        {
            Assert.AreEqual(
                BhapticsEventGenerator.BuildSource(new[] { "shoot", "hit" }),
                BhapticsEventGenerator.BuildSource(new[] { "hit", "shoot" }));
        }

        [Test]
        public void BuildSource_KeepsOneConstant_WhenTwoEventsShareAName()
        {
            LogAssert.Expect(LogType.Warning, new Regex("No constant for the event \"hit_1\""));

            string source = BhapticsEventGenerator.BuildSource(new[] { "hit_1", "hit-1" });

            StringAssert.Contains("public const string HIT_1 = \"hit-1\";", source);
            StringAssert.DoesNotContain("\"hit_1\"", source);
        }

        [Test]
        public void BuildSource_EscapesTheEventName()
        {
            string source = BhapticsEventGenerator.BuildSource(new[] { "a\"b\\c" });

            StringAssert.Contains("public const string A_B_C = \"a\\\"b\\\\c\";", source);
        }
    }
}
