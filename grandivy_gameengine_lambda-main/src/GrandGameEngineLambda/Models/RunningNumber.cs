using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

public partial class RunningNumber
{
    [Key]
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }
}
