using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktiCode_2
{
    internal class HtmlElement
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<string> Attributes { get; set; } = new List<string>();
        public List<string> Classes { get; set; } = new List<string>();
        public List<string> InnerHtml { get; set; } = new List<string>();
        public HtmlElement Parent { get; set; }
        public List<HtmlElement> Children { get; set; } = new List<HtmlElement>();

        public HtmlElement() { }

        public HtmlElement(string name)
        {
            Name = name;
        }

        // פונקציה להוספת ילד
        public void AddChild(HtmlElement child)
        {
            child.Parent = this;       // עדכון ההורה של הילד
            Children.Add(child);       // הוספה לרשימת הילדים
        }

        public IEnumerable<HtmlElement> Descendants()
        {
            var queue = new Queue<HtmlElement>();  // תור לשמירת האלמנטים
            queue.Enqueue(this);                    // מתחילים מהאלמנט הנוכחי (this)

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();     // שליפת האלמנט מהתור
                yield return current;              // מחזירים אותו למי שקורא את הפונקציה

                // הוספת כל הילדים שלו לתור
                foreach (var child in current.Children)
                {
                    queue.Enqueue(child);
                }
            }
        }

        public IEnumerable<HtmlElement> Ancestors()
        {
            var current = this.Parent;           // מתחילים מהאב הישיר
            while (current != null)
            {
                yield return current;            // מחזירים את האב הנוכחי
                current = current.Parent;        // עולים עוד רמה למעלה
            }
        }

        public IEnumerable<HtmlElement> FindBySelector(Selector selector)
        {
            var results = new HashSet<HtmlElement>(); // <-- שינינו מ-List ל-HashSet

            void Recurse(HtmlElement element, Selector sel)
            {
                foreach (var desc in element.Descendants())
                {
                    bool matches = true;
                    if (!string.IsNullOrEmpty(sel.TagName))
                        matches &= desc.Name == sel.TagName;
                    if (!string.IsNullOrEmpty(sel.Id))
                        matches &= desc.Id == sel.Id;
                    if (sel.Classes.Count > 0)
                        matches &= sel.Classes.All(c => desc.Classes.Contains(c));

                    if (matches)
                    {
                        if (sel.Child != null)
                            Recurse(desc, sel.Child);
                        else
                            results.Add(desc); // HashSet ימנע כפילויות אוטומטית
                    }
                }
            }

            Recurse(this, selector);
            return results; // HashSet עדיין מיישם IEnumerable<HtmlElement>
        }

        private bool MatchesSelector(HtmlElement element, Selector selector)
        {
            // בדיקת שם תגית
            if (!string.IsNullOrEmpty(selector.TagName) && element.Name != selector.TagName)
                return false;

            // בדיקת id
            if (!string.IsNullOrEmpty(selector.Id) && element.Id != selector.Id)
                return false;

            // בדיקת classes
            if (selector.Classes.Count > 0)
            {
                var elementClasses = element.Classes ?? new List<string>();
                if (!selector.Classes.All(c => elementClasses.Contains(c)))
                    return false;
            }

            return true;
        }




    }

}

