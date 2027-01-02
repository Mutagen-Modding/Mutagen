using Mutagen.Bethesda.Plugins.Binary.Streams;
using Mutagen.Bethesda.Plugins.Binary.Translations;
using Mutagen.Bethesda.Plugins.Meta;
using Mutagen.Bethesda.Translations.Binary;
using Noggog;
using Shouldly;
using Xunit;

namespace Mutagen.Bethesda.UnitTests.Plugins.Binary.Translations;

public class PercentBinaryTranslationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(29)]
    [InlineData(57)]
    [InlineData(58)]
    [InlineData(100)]
    public void ByteHundredKeepsWholePercents(byte hundredths)
    {
        var stream = new MemoryStream();
        var writer = new MutagenWriter(stream, GameConstants.SkyrimSE);

        PercentBinaryTranslation.Write(writer, new Percent(hundredths / 100d), FloatIntegerType.ByteHundred);

        stream.ToArray().ShouldBe([hundredths]);
        PercentBinaryTranslation.GetPercent(stream.ToArray(), FloatIntegerType.ByteHundred)
            .ShouldBe(new Percent(hundredths / 100d));
    }
}
