using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kolok
{
    public enum WeekDays
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }

    internal class Lesson
    {
        public string label;
        public int number;
        public int weekNumber;
        public WeekDays weekDay;
        public string groupNumber;

        private static int currentLetter = 0;
        private static Random rnd = new Random();
        private static string[] groups = { "11", "12", "13" };

        private static List<Lesson> createdLessons;
        static Lesson()
        {
            createdLessons = new List<Lesson>();
        }

        public Lesson(string label, int number, int weekNumber, WeekDays weekDay, string groupNumber)
        {
            this.label = label;
            this.number = number;
            this.weekNumber = weekNumber;
            this.weekDay = weekDay;
            this.groupNumber = groupNumber;
        }

        public override string ToString()
        {
            string dayInRus = "";
            switch (weekDay)
            {
                case WeekDays.Monday: dayInRus = "понедельник"; break;
                case WeekDays.Tuesday: dayInRus = "вторник"; break;
                case WeekDays.Wednesday: dayInRus = "среда"; break;
                case WeekDays.Thursday: dayInRus = "четверг"; break;
                case WeekDays.Friday: dayInRus = "пятница"; break;
                case WeekDays.Saturday: dayInRus = "суббота"; break;
                case WeekDays.Sunday: dayInRus = "воскресенье"; break;
            }

            string weekInRus = "";
            switch (weekNumber)
            {
                case 0: weekInRus = "каждую неделю"; break;
                case 1: weekInRus = "первая неделя"; break;
                case 2: weekInRus = "вторая неделя"; break;
            }

            return $"{label}., {number} пара {dayInRus}, {groupNumber} группа, {weekInRus}";
        }

    }


}

