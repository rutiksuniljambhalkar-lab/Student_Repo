using System;
using System.Collections.Generic;

namespace StudentApplication.Models;

public partial class Teacher
{
    public int TeacherId { get; set; }

    public string TeacherName { get; set; } = null!;

    public string TeacherEmail { get; set; } = null!;

    public string TeacherPhone { get; set; } = null!;

    public string TeacherAddress { get; set; } = null!;
}
