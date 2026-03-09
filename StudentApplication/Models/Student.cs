using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentApplication.Models;

public partial class Students
{

    [Key]
    public int StudentId { get; set; }

    public string StudentName { get; set; } = null!;

    public string StudentEmail { get; set; } = null!;

    public string StudentPhone { get; set; } = null!;

    public string StudentAddress { get; set; } = null!;
}
