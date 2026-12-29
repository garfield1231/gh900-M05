using TextUtilsLib;
using Xunit;

namespace TextUtilsLib.Tests;

public sealed class TextUtilsTests
{
    [Theory]
    // 正常輸入、大小寫及標點符號應依字元反轉。
    [InlineData("hello", "olleh")]
    [InlineData("Hello", "olleH")]
    [InlineData("a-b", "b-a")]
    [InlineData("12345", "54321")]
    [InlineData("", "")]
    public void ReverseString_一般輸入應正確反轉(string input, string expected)
    {
        string actual = TextUtils.ReverseString(input);

        Assert.Equal(expected, actual);
    }

    [Fact]
    // 傳入 null 時應觸發 ArgumentNullException。
    public void ReverseString_傳入Null應拋出ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => TextUtils.ReverseString(null!));
    }

    [Theory]
    // 正常迴文及忽略大小寫與標點符號的迴文應回傳 true。
    [InlineData("RaceCar")]
    [InlineData("A man, a plan, a canal: Panama")]
    [InlineData("No lemon, no melon")]
    [InlineData("12321")]
    [InlineData("")]
    [InlineData("!@#$")]
    public void IsPalindrome_迴文或清理後為空字串應回傳True(string input)
    {
        Assert.True(TextUtils.IsPalindrome(input));
    }

    [Theory]
    // 非迴文輸入應回傳 false。
    [InlineData("hello")]
    [InlineData("race a car")]
    [InlineData("hello world")]
    public void IsPalindrome_非迴文應回傳False(string input)
    {
        Assert.False(TextUtils.IsPalindrome(input));
    }

    [Fact]
    // 傳入 null 時應觸發 ArgumentNullException。
    public void IsPalindrome_傳入Null應拋出ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => TextUtils.IsPalindrome(null!));
    }

    [Theory]
    // 重複單字應累加次數且大小寫應被忽略。
    [InlineData("apple banana apple", "apple", 2)]
    [InlineData("APPLE Banana apple!", "apple", 2)]
    [InlineData("one, TWO! one? two.", "two", 2)]
    public void WordFrequency_重複單字應累加次數(
        string input,
        string word,
        int expectedCount)
    {
        Dictionary<string, int> actual =
            TextUtils.WordFrequency(input);

        Assert.Equal(expectedCount, actual[word]);
    }

    [Fact]
    // 結果應依出現次數由高到低排序。
    public void WordFrequency_應依出現次數由高到低排序()
    {
        KeyValuePair<string, int>[] actual =
            TextUtils.WordFrequency(
                    "pear apple banana apple pear banana banana")
                .ToArray();

        Assert.Equal(
            new[]
            {
                new KeyValuePair<string, int>("banana", 3),
                new KeyValuePair<string, int>("pear", 2),
                new KeyValuePair<string, int>("apple", 2)
            },
            actual);
    }

    [Fact]
    // 相同次數的單字會依原始字典列舉順序輸出，測試以鍵集合驗證結果。
    public void WordFrequency_相同次數應包含相同集合()
    {
        Dictionary<string, int> actual =
            TextUtils.WordFrequency(
                "apple banana cherry apple banana cherry");

        Assert.Equal(2, actual["apple"]);
        Assert.Equal(2, actual["banana"]);
        Assert.Equal(2, actual["cherry"]);
        Assert.Equal(3, actual.Count);
    }

    [Fact]
    // 標點符號會被移除，大小寫會被忽略。
    public void WordFrequency_標點符號與大小寫應正確處理()
    {
        Dictionary<string, int> actual =
            TextUtils.WordFrequency(
                "Hello, world! HELLO.");

        Assert.Equal(2, actual["hello"]);
        Assert.Equal(1, actual["world"]);
        Assert.Equal(2, actual.Count);
    }

    [Theory]
    // 空字串、空白字串或只有標點符號的輸入應回傳空字典。
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("，。！？")]
    public void WordFrequency_空白或只有標點應回傳空字典(string input)
    {
        Dictionary<string, int> actual =
            TextUtils.WordFrequency(input);

        Assert.Empty(actual);
    }

    [Fact]
    // 傳入 null 時應觸發 ArgumentNullException。
    public void WordFrequency_傳入Null應拋出ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => TextUtils.WordFrequency(null!));
    }
}
