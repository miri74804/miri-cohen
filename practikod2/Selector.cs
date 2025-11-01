using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practikod2
{
    internal class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; }
        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        public Selector()
        {
            TagName = "";
            Id = "";
            Classes = new List<string>();
        }

        // ממירה מחרוזת שאילתה ל-Selector עם היררכיה
        public static Selector FromQuery(string query, string[] htmlTags)
        {
            var parts = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var root = new Selector(); // root ריק
            var current = root;

            foreach (var part in parts)
            {
                var newSelector = new Selector { Parent = current };
                current.Child = newSelector;

                string remaining = part;

                // 1. מזהה (Id)
                int hashIndex = remaining.IndexOf('#');
                if (hashIndex >= 0)
                {
                    int nextDot = remaining.IndexOf('.', hashIndex);
                    if (nextDot >= 0)
                    {
                        newSelector.Id = remaining.Substring(hashIndex + 1, nextDot - hashIndex - 1);
                        remaining = remaining.Remove(hashIndex, nextDot - hashIndex);
                    }
                    else
                    {
                        newSelector.Id = remaining.Substring(hashIndex + 1);
                        remaining = remaining.Remove(hashIndex);
                    }
                }

                // 2. קלאסים
                var classParts = remaining.Split('.', StringSplitOptions.RemoveEmptyEntries);
                if (classParts.Length > 1 || (classParts.Length == 1 && remaining.StartsWith(".")))
                {
                    foreach (var cls in classParts.Skip(1))
                        newSelector.Classes.Add(cls);
                }

                // 3. תגית (TagName)
                string tagCandidate = classParts[0];
                if (!string.IsNullOrEmpty(tagCandidate) && htmlTags.Contains(tagCandidate, StringComparer.OrdinalIgnoreCase))
                {
                    newSelector.TagName = tagCandidate;
                }

                current = newSelector;
            }

            return root.Child; // מחזירים את הסלקטור הראשון האמיתי
        }

    }
}
