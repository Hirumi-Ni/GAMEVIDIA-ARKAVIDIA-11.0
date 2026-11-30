using System.Collections.Generic;

public static class CircuitSolver
{
    const int MaxDepth = 64;

    public static int ConnectedSources { get; private set; }
    public static int TotalSources { get; private set; }
    public static bool AllSourcesConnected => TotalSources > 0 && ConnectedSources == TotalSources;

    public static void Refresh()
    {
        var usedOutputs = new HashSet<Port>();
        foreach (var node in CircuitNode.All)
            foreach (var input in node.Inputs)
                if (input != null && input.Source != null)
                    usedOutputs.Add(input.Source);

        TotalSources = 0;
        ConnectedSources = 0;
        foreach (var node in CircuitNode.All)
        {
            if (node is SourceNode src)
            {
                TotalSources++;
                if (src.Output != null && usedOutputs.Contains(src.Output))
                    ConnectedSources++;
            }
        }

        foreach (var node in CircuitNode.All)
            Evaluate(node, 0);

        foreach (var node in CircuitNode.All)
        {
            if (node is ExitChuteNode chute) chute.UpdateCounter();
            if (node is SinkNode sink) sink.Apply(sink.LastOutput);
        }

        CableRenderer.RedrawAll();
    }

    public static void DisconnectOutput(Port outputPort)
    {
        if (outputPort == null) return;

        foreach (var node in CircuitNode.All)
            foreach (var input in node.Inputs)
                if (input != null && input.Source == outputPort)
                    input.Source = null;

        Refresh();
    }

    static bool Evaluate(CircuitNode node, int depth)
    {
        if (node == null || depth > MaxDepth) return false;

        var inputs = node.Inputs;
        var values = new bool[inputs.Length];
        var hasInput = new bool[inputs.Length];

        for (int i = 0; i < inputs.Length; i++)
        {
            var src = inputs[i] != null ? inputs[i].Source : null;
            hasInput[i] = src != null;
            values[i] = src != null && Evaluate(src.Owner, depth + 1);
        }

        node.LastOutput = node.Evaluate(values, hasInput);
        return node.LastOutput;
    }
}