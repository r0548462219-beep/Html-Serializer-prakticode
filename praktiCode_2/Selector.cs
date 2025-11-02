using System;
using System.Collections.Generic;
using System.Linq;

namespace praktiCode_2
{
    internal class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; } = new List<string>();
        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        public Selector() { }

        public Selector(string tagName, string id = null, List<string> classes = null)
        {
            TagName = tagName;
            Id = id;
            if (classes != null)
                Classes = classes;
        }

        public void AddChild(Selector child)
        {
            Child = child;
            child.Parent = this;
        }

        // ---- מימוש FromCssQuery ----
        public static Selector FromCssQuery(string query)
        {
            var parts = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Selector root = null;
            Selector current = null;

            foreach (var part in parts)
            {
                string tag = null;
                string id = null;
                List<string> classes = new List<string>();

                string temp = part;

                // בדיקה אם יש id (#)
                int hashIndex = temp.IndexOf('#');
                if (hashIndex != -1)
                {
                    id = temp.Substring(hashIndex + 1);
                    temp = temp.Substring(0, hashIndex);
                }

                // בדיקה אם יש class (.)
                var classParts = temp.Split('.', StringSplitOptions.RemoveEmptyEntries);
                if (classParts.Length > 0)
                {
                    tag = classParts[0].Length > 0 ? classParts[0] : null;
                    if (classParts.Length > 1)
                        classes.AddRange(classParts.Skip(1));
                }

                var selector = new Selector(tag, id, classes);

                if (root == null)
                {
                    root = selector;
                    current = root;
                }
                else
                {
                    current.AddChild(selector);
                    current = selector;
                }
            }

            return root;
        }
    }
}
