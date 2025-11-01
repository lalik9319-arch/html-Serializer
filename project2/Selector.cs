using System;
using System.Collections.Generic;
using System.Linq;

internal class Selector
{
    public string TagName { get; set; }
    public string Id { get; set; }
    public List<string> Classes { get; set; } = new List<string>();

    public Selector Parent { get; set; }
    public Selector Child { get; set; }

    // פונקציה סטטית שממירה מחרוזת של CSS Selector לעץ של Selectors
    public static Selector FromString(string query, string[] validTags = null)
    {
        if (validTags == null) validTags = Array.Empty<string>();

        // 1. פיצול לפי רווחים - כל רמה מייצגת חלק אחר בעץ
        var levels = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        // 2. יצירת השורש והגדרת current
        var root = new Selector();
        var current = root;

        // 3. לולאה על כל רמת שאילתה
        foreach (var level in levels)
        {
            // פיצול לפי # ו-. כדי לזהות id ו-class
            string tagPart = null;
            string idPart = null;
            List<string> classParts = new List<string>();

            int index = 0;
            while (index < level.Length)
            {
                if (level[index] == '#')
                {
                    int next = level.IndexOfAny(new char[] { '.', '#' }, index + 1);
                    if (next == -1) next = level.Length;
                    idPart = level.Substring(index + 1, next - index - 1);
                    index = next;
                }
                else if (level[index] == '.')
                {
                    int next = level.IndexOfAny(new char[] { '.', '#' }, index + 1);
                    if (next == -1) next = level.Length;
                    classParts.Add(level.Substring(index + 1, next - index - 1));
                    index = next;
                }
                else
                {
                    int next = level.IndexOfAny(new char[] { '.', '#' }, index);
                    if (next == -1) next = level.Length;
                    tagPart = level.Substring(index, next - index);
                    index = next;
                }
            }

            // עדכון הסלקטור הנוכחי
            if (!string.IsNullOrEmpty(tagPart) && (validTags.Length == 0 || validTags.Contains(tagPart)))
                current.TagName = tagPart;
            if (!string.IsNullOrEmpty(idPart))
                current.Id = idPart;
            if (classParts.Count > 0)
                current.Classes.AddRange(classParts);

            // יצירת Child חדש אם לא סיום
            if (level != levels.Last())
            {
                var child = new Selector { Parent = current };
                current.Child = child;
                current = child;
            }
        }

        return root;
    }
}
