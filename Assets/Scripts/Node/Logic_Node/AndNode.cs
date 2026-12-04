using System;

public class AndNode : CircuitNode
{
    public override bool Evaluate(bool[] v) => Array.TrueForAll(v, x => x);
}