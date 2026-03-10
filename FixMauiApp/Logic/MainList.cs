using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FixMauiApp.Models;

namespace FixMauiApp.Logic
{
    public static class MainList
    {
        public static List<Term> Terms { get; set; } = new List<Term>();
    

    public static void AddTerm(Term term)
        {
            Terms.Add(term);
        }
    }
}
