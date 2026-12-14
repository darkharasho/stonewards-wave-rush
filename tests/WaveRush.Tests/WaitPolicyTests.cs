using WaveRush;
using Xunit;

public class WaitPolicyTests
{
    [Fact]
    public void HardModeNeverWaits() => Assert.Equal(0f, WaitPolicy.CappedWait(40f, hardMode: true, maxGap: 15f));

    [Fact]
    public void LongGapIsCapped() => Assert.Equal(15f, WaitPolicy.CappedWait(40f, hardMode: false, maxGap: 15f));

    [Fact]
    public void ShortGapIsKept() => Assert.Equal(5f, WaitPolicy.CappedWait(5f, hardMode: false, maxGap: 15f));

    [Fact]
    public void ZeroCapKeepsGameTiming() => Assert.Equal(40f, WaitPolicy.CappedWait(40f, hardMode: false, maxGap: 0f));

    [Fact]
    public void NegativeRequestIsZero() => Assert.Equal(0f, WaitPolicy.CappedWait(-1f, hardMode: false, maxGap: 15f));

    [Theory]
    [InlineData(true, 0, 0, 2f, 2f, true)]   // clear for the full delay
    [InlineData(true, 0, 0, 1.9f, 2f, false)] // not clear long enough yet
    [InlineData(true, 1, 0, 5f, 2f, false)]   // an enemy is still alive
    [InlineData(true, 2, 2, 2f, 2f, true)]    // at the threshold counts as clear
    [InlineData(false, 0, 0, 9f, 2f, false)]  // rushing turned off
    [InlineData(true, 0, 0, 0f, 0f, true)]    // no breather: go as soon as clear
    public void Rush(bool enabled, int alive, int threshold, float clearFor, float delay, bool expected) =>
        Assert.Equal(expected, WaitPolicy.ShouldRush(enabled, alive, threshold, clearFor, delay));
}
