using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CourseworkFilmoteka.Models;

public partial class Director
{
    public int DirectorId { get; set; }

    [Display(Name = "Повне ім'я")]
    public string FullName { get; set; } = null!;

    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
