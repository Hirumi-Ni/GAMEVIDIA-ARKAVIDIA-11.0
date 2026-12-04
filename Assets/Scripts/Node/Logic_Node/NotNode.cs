public class NotNode : CircuitNode
{
    public override bool Evaluate(bool[] values, bool[] hasInput)
    {
        if (values == null || values.Length == 0) return false;
        if (hasInput != null && !hasInput[0]) return false;

        return !values[0];
    }

    public override bool Evaluate(bool[] values)
    {
        if (values == null || values.Length == 0) return false;
        return !values[0];
    }
}