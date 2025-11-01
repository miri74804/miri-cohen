using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace practikod2
{
    internal class HtmlElement
    {

        public string Id { get; set; }
        public string Name { get; set; }
        public Dictionary<string, string> Attributes { get; set; }
        public List<string> Classes { get; set; }
        public string InnerHtml { get; set; }
        public HtmlElement Parent { get; set; }
        public List<HtmlElement> Children { get; set; }

        public HtmlElement()
        {
            Id = "";
            Name = "";
            Attributes = new Dictionary<string, string>();
            Classes = new List<string>();
            InnerHtml = "";
            Children = new List<HtmlElement>();
        }

        // --- פונקצית Descendants באמצעות Queue ---
        public IEnumerable<HtmlElement> Descendants()
        {
            var queue = new Queue<HtmlElement>();
            queue.Enqueue(this);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                yield return current;

                foreach (var child in current.Children)
                    queue.Enqueue(child);
            }
        }

        // --- פונקצית Ancestors ---
        public IEnumerable<HtmlElement> Ancestors()
        {
            var current = this.Parent;
            while (current != null)
            {
                yield return current;
                current = current.Parent;
            }
        }

        // --- מציאת אלמנטים לפי Selector ---
        public List<HtmlElement> FindBySelector(Selector selector)
        {
            var resultsSet = new HashSet<HtmlElement>();
            FindRecursive(this, selector, resultsSet);
            return resultsSet.ToList(); 
        }

        private void FindRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> results)
        {
            foreach (var desc in element.Descendants())
            {
                if (MatchesSelector(desc, selector))
                {
                    if (selector.Child != null)
                    {
                        foreach (var childDesc in desc.Children)
                            FindRecursive(childDesc, selector.Child, results);
                    }
                    else
                    {
                        results.Add(desc);
                    }
                }
            }
        }

        private bool MatchesSelector(HtmlElement element, Selector selector)
        {
            bool tagMatch = string.IsNullOrEmpty(selector.TagName) ||
                            string.Equals(element.Name, selector.TagName, StringComparison.OrdinalIgnoreCase);

            bool idMatch = string.IsNullOrEmpty(selector.Id) ||
                           (element.Attributes.TryGetValue("id", out string idValue) && idValue == selector.Id);

            bool classesMatch = selector.Classes.All(cls => element.Classes.Contains(cls));

            return tagMatch && idMatch && classesMatch;
        }

    }
}