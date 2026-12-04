public class XorNode : CircuitNode
{
    public override bool Evaluate(bool[] values, bool[] hasInput)
    {
        if (values == null || values.Length == 0) return false;

        int activeCount = 0;
        int connectedCount = 0;

        for (int i = 0; i < values.Length; i++)
        {
            bool connected = hasInput == null || (i < hasInput.Length && hasInput[i]);
            if (connected)
            {
                connectedCount++;
                if (values[i]) activeCount++;
            }
        }

        return connectedCount > 0 && (activeCount % 2 == 1);
    }

    public override bool Evaluate(bool[] values)
    {
        if (values == null || values.Length == 0) return false;

        int activeCount = 0;
        for (int i = 0; i < values.Length; i++) if (values[i]) activeCount++;

        return activeCount % 2 == 1;
    }
}