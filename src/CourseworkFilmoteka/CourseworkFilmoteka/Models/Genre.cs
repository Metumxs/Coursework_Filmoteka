using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CourseworkFilmoteka.Models;

public partial class Genre
{
    public int GenreId { get; set; }

    [Display(Name = "Назва")]
    public string Name { get; set; } = null!;

    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
