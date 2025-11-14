using System;
using System.Collections.Generic;

namespace CourseworkFilmoteka.Models;

public partial class Movie
{
    public int MovieId { get; set; }

    public string Title { get; set; } = null!;

    public string? OriginalTitle { get; set; }

    public int? ReleaseYear { get; set; }

    public int? DurationMinutes { get; set; }

    public string? Description { get; set; }

    public string? PosterUrl { get; set; }

    public DateOnly? ViewDate { get; set; }

    public int? PersonalRating { get; set; }

    public string? PersonalComment { get; set; }

    public virtual ICollection<Actor> Actors { get; set; } = new List<Actor>();

    public virtual ICollection<Director> Directors { get; set; } = new List<Director>();

    public virtual ICollection<Genre> Genres { get; set; } = new List<Genre>();
}
