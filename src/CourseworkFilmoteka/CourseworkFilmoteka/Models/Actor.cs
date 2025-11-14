using System;
using System.Collections.Generic;

namespace CourseworkFilmoteka.Models;

public partial class Actor
{
    public int ActorId { get; set; }

    public string FullName { get; set; } = null!;

    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
