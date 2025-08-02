using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiProyecto_04.Models;

[Table("Im253e04libro")] 
public partial class Im253e04libro
{
    public Guid Id { get; set; }

    public string? Autor { get; set; }

    public string? Editorial { get; set; }

    public string? Isbn { get; set; }

    public string? Foto { get; set; }
}
