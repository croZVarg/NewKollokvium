using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kolok
{
    internal class Schedule
    {
        public string Name { get; set; }
        List<Lesson> listLesson;
        public Schedule (string name)
        {
            Name = name;
            listLesson = new List<Lesson>();
        }
        public void Add(Lesson lesson)
        {
            listLesson.Add(lesson);
        }
    }
}
