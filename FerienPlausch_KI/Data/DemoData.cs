using System;
using System.Collections.Generic;
using System.Text;
using FerienPlausch.Models;

namespace FerienPlausch.Data;

public static class DemoData
{
    public static List<HolidayActivity> Activities { get; } = new()
    {
        new HolidayActivity
        {
            Id = 1,
            Title = "Kletterspass im Wald",
            Location = "Abenteuerpark Tannenfels",
            Category = "Sport",
            MinAge = 8,
            MaxAge = 14,
            Description = "Kinder klettern gesichert durch verschiedene Parcours im Wald."
        },
        new HolidayActivity
        {
            Id = 2,
            Title = "Roboter bauen",
            Location = "Jugendzentrum TechnikLab",
            Category = "Technik",
            MinAge = 10,
            MaxAge = 16,
            Description = "Teilnehmende bauen kleine Roboter und programmieren einfache Bewegungen."
        },
        new HolidayActivity
        {
            Id = 3,
            Title = "Malkurs Fantasy-Welten",
            Location = "Atelier Farbenfroh",
            Category = "Kreativ",
            MinAge = 7,
            MaxAge = 13,
            Description = "Kinder gestalten eigene Fantasiewelten mit Wasserfarben und Stiften."
        }
    };
}