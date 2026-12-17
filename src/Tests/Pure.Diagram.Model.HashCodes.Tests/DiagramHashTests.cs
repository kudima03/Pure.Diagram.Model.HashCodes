using System.Collections;
using Pure.Primitives.String.Operations;
using String = Pure.Primitives.String.String;

namespace Pure.Diagram.Model.HashCodes.Tests;

public sealed record DiagramHashTests
{
    [Fact]
    public void Determined()
    {
        Assert.Equal(
            "6CE29DE7DA8AFFE86C9E228D9F9F608B985F20F488A2F5E4AD2413492033BBFA",
            new HexString(
                new DiagramHash(
                    new Diagram(
                        new String("edrfbhnju"),
                        new String("qwskoimj"),
                        new DiagramType(new String("yguvhf")),
                        [
                            new DiagramSeries(
                                new String("frdtgnhji"),
                                new String("rdfesnjhiuk"),
                                new String("#4E79A7")
                            ),
                            new DiagramSeries(
                                new String("dfvnjkhldfg"),
                                new String("nfjtrdkhigv"),
                                new String("#F28E2B")
                            ),
                        ]
                    )
                )
            ).TextValue
        );
    }

    [Fact]
    public void SeriesColorAffectsHash()
    {
        Assert.NotEqual(
            new HexString(
                new DiagramHash(
                    new Diagram(
                        new String("edrfbhnju"),
                        new String("qwskoimj"),
                        new DiagramType(new String("yguvhf")),
                        [
                            new DiagramSeries(
                                new String("frdtgnhji"),
                                new String("rdfesnjhiuk"),
                                new String("#4E79A7")
                            ),
                        ]
                    )
                )
            ).TextValue,
            new HexString(
                new DiagramHash(
                    new Diagram(
                        new String("edrfbhnju"),
                        new String("qwskoimj"),
                        new DiagramType(new String("yguvhf")),
                        [
                            new DiagramSeries(
                                new String("frdtgnhji"),
                                new String("rdfesnjhiuk"),
                                new String("#F28E2B")
                            ),
                        ]
                    )
                )
            ).TextValue
        );
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IEnumerable hash = new DiagramHash(
            new Diagram(
                new String("edrfbhnju"),
                new String("qwskoimj"),
                new DiagramType(new String("yguvhf")),
                [
                    new DiagramSeries(
                        new String("frdtgnhji"),
                        new String("rdfesnjhiuk"),
                        new String("#4E79A7")
                    ),
                    new DiagramSeries(
                        new String("dfvnjkhldfg"),
                        new String("nfjtrdkhigv"),
                        new String("#F28E2B")
                    ),
                ]
            )
        );

        ICollection<byte> bytes = [with(32)];

        foreach (object b in hash)
        {
            bytes.Add((byte)b);
        }

        Assert.Equal(
            "6CE29DE7DA8AFFE86C9E228D9F9F608B985F20F488A2F5E4AD2413492033BBFA",
            Convert.ToHexString([.. bytes])
        );
    }
}
