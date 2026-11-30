using System;

public class OrNode : CircuitNode
{
    public override bool Evaluate(bool[] v) => Array.Exists(v, x => x);
}