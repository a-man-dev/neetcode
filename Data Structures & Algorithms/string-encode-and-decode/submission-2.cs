public class Solution {

    public string Encode(IList<string> strs) {
        var builder = new StringBuilder();

        foreach (var s in strs) {
            builder.Append($"{s.Length}#{s}");
        }

        return builder.ToString();
    }

    public List<string> Decode(string s) {
        var words = new List<string>();
        var i = 0;

        while (i < s.Length) {
            var delimiter = s.IndexOf('#', i);
            var length = int.Parse(s.Substring(i, delimiter - i));
            var start = delimiter + 1;

            words.Add(s.Substring(start, length));
            i = start + length;
        }

        return words;
    }
}
