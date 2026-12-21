using System.Collections;
using Pure.Primitives.String.Operations;
using String = Pure.Primitives.String.String;

namespace Pure.Diagram.Model.HashCodes.Tests;

public sealed record DiagramTypeHashTests
{
    [Fact]
    public void Determined()
    {
        Assert.Equal(
            "BA5EAC2E04CB53F7B7BA26B44FBE28E4FDE6976D6B1F1947D4B70BB180062FD8",
            new HexString(
                new DiagramTypeHash(new DiagramType(new String("fhbnuiglvj")))
            ).TextValue
        );
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IEnumerable hash = new DiagramTypeHash(new DiagramType(new String("fhbnuiglvj")));

        ICollection<byte> bytes = [with(32)];

        foreach (object b in hash)
        {
            bytes.Add((byte)b);
        }

        Assert.Equal(
            "BA5EAC2E04CB53F7B7BA26B44FBE28E4FDE6976D6B1F1947D4B70BB180062FD8",
            Convert.ToHexString([.. bytes])
        );
    }
}
