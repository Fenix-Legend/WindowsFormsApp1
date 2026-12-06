using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    internal class Mods
    {
        public string Name { get; set; }
        public string Version { get; set; }
        public string Category { get; set; }
public Mods(string name, string version, string category)
        {
            Name = name;
            Version = version;
            Category = category;
        }
        public override string ToString()
        {
            return $"{Name} [{Version}] — {Category}";
        }
    }
}
