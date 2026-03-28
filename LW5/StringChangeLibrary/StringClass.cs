using System;

namespace StringChangeLibrary
{
    public class StringClass
    {
        public string SortWords(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";

            var words = value.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            Array.Sort(words);

            return string.Join(" ", words);
        }
    }
}