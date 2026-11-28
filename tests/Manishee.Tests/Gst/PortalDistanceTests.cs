using Manishee.Domain.Gst;

namespace Manishee.Tests.Gst;

public class PortalDistanceTests
{
    [Theory]
    [InlineData("{\"status_cd\":\"1\",\"data\":{\"EwbNo\":351009999999},\"alert\":\", Distance between these two pincodes is 172, \"}", 172.0)]
    [InlineData("{\"data\":{\"Remarks\":\"Distance between 600001 and 560001 is 345\"}}", 345.0)]
    [InlineData("DISTANCE BETWEEN these two pincodes is 12.5 km", 12.5)]
    public void The_kilometres_the_portal_calculated(string reply, double expected) =>
        Assert.Equal(expected, EDocOptions.PortalDistance(reply));

    [Theory]
    [InlineData("{\"status_cd\":\"1\",\"data\":{\"EwbNo\":351009999999,\"EwbDt\":\"2026-10-15 10:21:00\"}}")]
    [InlineData("Distance between these two pincodes is 0")]
    [InlineData("")]
    [InlineData(null)]
    public void Nothing_when_the_reply_does_not_say(string? reply) =>
        Assert.Null(EDocOptions.PortalDistance(reply));
}
