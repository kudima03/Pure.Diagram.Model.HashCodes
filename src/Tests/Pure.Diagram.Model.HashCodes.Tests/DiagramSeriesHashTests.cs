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
            "C8F980410FA84DD55A0A953C70293BD8A719135C53D7FFDBD3CA43252B69BA77",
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
            "C8F980410FA84DD55A0A953C70293BD8A719135C53D7FFDBD3CA43252B69BA77",
            Convert.ToHexString([.. bytes])
        );
    }
}
