public class Solution {

    public string Encode(IList<string> strs) {
        var builder = new StringBuilder();

        foreach(var str in strs) {
            builder.Append($"{str.Length}#");
            builder.Append(str);
        }

        return builder.ToString();
    }

    public List<string> Decode(string s) {

        var result = new List<string>();

        var i = 0;

        while(i < s.Length) {
            var delimeterIndex = s.IndexOf('#', i);

            var length = int.Parse(s.Substring(i, delimeterIndex - i));

            var start = delimeterIndex + 1;
            result.Add(s.Substring(start, length));

            i = start + length;

        }

        return result;
   }
}
