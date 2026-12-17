using System.Collections;
using Pure.Primitives.String.Operations;
using String = Pure.Primitives.String.String;

namespace Pure.Diagram.Model.HashCodes.Tests;

public sealed record DiagramSeriesHashTests
{
    [Fact]
    public void Determined()
    {
        Assert.Equal(
            "BDA100BEF1A6D463C4AC1A3AEB53D8989B610109350D40653E615B9BE5F169DB",
            new HexString(
                new DiagramSeriesHash(
                    new DiagramSeries(
                        new String("fhbnuiglvj"),
                        new String("dhnjufiblsr"),
                        new String("#1A2B3C")
                    )
                )
            ).TextValue
        );
    }

    [Fact]
    public void ColorAffectsHash()
    {
        Assert.NotEqual(
            new HexString(
                new DiagramSeriesHash(
                    new DiagramSeries(
                        new String("fhbnuiglvj"),
                        new String("dhnjufiblsr"),
                        new String("#1A2B3C")
                    )
                )
            ).TextValue,
            new HexString(
                new DiagramSeriesHash(
                    new DiagramSeries(
                        new String("fhbnuiglvj"),
                        new String("dhnjufiblsr"),
                        new String("#FF0000")
                    )
                )
            ).TextValue
        );
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IEnumerable hash = new DiagramSeriesHash(
            new DiagramSeries(
                new String("fhbnuiglvj"),
                new String("dhnjufiblsr"),
                new String("#1A2B3C")
            )
        );

        ICollection<byte> bytes = [with(32)];

        foreach (object b in hash)
        {
            bytes.Add((byte)b);
        }

        Assert.Equal(
            "BDA100BEF1A6D463C4AC1A3AEB53D8989B610109350D40653E615B9BE5F169DB",
            Convert.ToHexString([.. bytes])
        );
    }
}
