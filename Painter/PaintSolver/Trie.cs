namespace Painter.PaintSolver;

public class Trie<T> {
    public T Value { get; init; }
    public List<Trie<T>> Nodes { get; init; }
}