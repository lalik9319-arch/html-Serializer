using project2;
using System;
using System.Collections.Generic;
using System.Linq;

internal static class HtmlQuery
{
    // פונקציה שמקבלת HtmlElement ושאילתה (Selector) ומחזירה רשימת HtmlElement תואמים ללא כפילויות
    public static List<HtmlElement> FindBySelector(HtmlElement root, Selector selector)
    {
        // HashSet כדי למנוע כפילויות
        var results = new HashSet<HtmlElement>();
        FindRecursive(root, selector, results);
        // בסוף מחזירים רשימה רגילה אם רוצים
        return results.ToList();
    }

    // פונקציה רקורסיבית
    private static void FindRecursive(HtmlElement currentElement, Selector currentSelector, HashSet<HtmlElement> results)
    {
        // 1. מקבלים את כל הצאצאים של האלמנט הנוכחי
        foreach (var descendant in currentElement.Descendants())
        {
            // 2. מסננים לפי הקריטריונים של הסלקטור
            bool tagMatch = string.IsNullOrEmpty(currentSelector.TagName) || descendant.Name == currentSelector.TagName;
            bool idMatch = string.IsNullOrEmpty(currentSelector.Id) || descendant.Id == currentSelector.Id;
            bool classesMatch = !currentSelector.Classes.Any() || currentSelector.Classes.All(c => descendant.Classes.Contains(c));

            if (tagMatch && idMatch && classesMatch)
            {
                // 3. אם זה הסלקטור האחרון, מוסיפים לתוצאה
                if (currentSelector.Child == null)
                {
                    results.Add(descendant); // HashSet מונע כפילויות אוטומטית
                }
                else
                {
                    // 4. אחרת, ריצים רקורסיה על הילד של הסלקטור
                    FindRecursive(descendant, currentSelector.Child, results);
                }
            }
        }
    }
}
