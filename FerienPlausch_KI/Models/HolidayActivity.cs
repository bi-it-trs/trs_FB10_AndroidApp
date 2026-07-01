using System;
using System.Collections.Generic;
using System.Text;

namespace FerienPlausch.Models;

public class HolidayActivity
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Location { get; set; } = "";
    public string Category { get; set; } = "";
    public int MinAge { get; set; }
    public int MaxAge { get; set; }
    public string Description { get; set; } = "";
}