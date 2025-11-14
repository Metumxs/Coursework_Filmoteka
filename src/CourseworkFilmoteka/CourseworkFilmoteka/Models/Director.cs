using System;
using System.Collections.Generic;

namespace CourseworkFilmoteka.Models;

public partial class Director
{
    public int DirectorId { get; set; }

    public string FullName { get; set; } = null!;

    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
