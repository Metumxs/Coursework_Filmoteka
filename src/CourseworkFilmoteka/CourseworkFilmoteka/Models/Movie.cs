using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // <-- 1. ДОДАЙ ЦЕЙ USING

namespace CourseworkFilmoteka.Models;

public partial class Movie
{
    public int MovieId { get; set; }

    [Required(ErrorMessage = "Назва є обов'язковою")] // NOT NULL
    [Display(Name = "Назва")]
    public string Title { get; set; } = null!;

    [Display(Name = "Оригінальна назва")]
    public string? OriginalTitle { get; set; }

    [Display(Name = "Рік випуску")]
    [Range(1889, 3000, ErrorMessage = "Рік випуску має бути пізніше 1888")] // CHECK
    public int? ReleaseYear { get; set; }

    [Display(Name = "Тривалість (хв.)")]
    [Range(1, 1000, ErrorMessage = "Тривалість має бути додатним числом")] // CHECK
    public int? DurationMinutes { get; set; }

    [Display(Name = "Опис")]
    public string? Description { get; set; }

    [Display(Name = "URL Постера")]
    [Url(ErrorMessage = "Будь ласка, введіть коректну URL-адресу")]
    public string? PosterUrl { get; set; }

    [Display(Name = "Дата перегляду")]
    public DateOnly? ViewDate { get; set; } // Ми перевіримо це вручну, бо [Range] для дат складний

    [Display(Name = "Особиста оцінка")]
    [Range(1, 10, ErrorMessage = "Оцінка має бути в діапазоні від 1 до 10!")] // CHECK
    public int? PersonalRating { get; set; }

    [Display(Name = "Коментар")]
    public string? PersonalComment { get; set; }

    // Колекції M:N залишаються без змін
    public virtual ICollection<Actor> Actors { get; set; } = new List<Actor>();
    public virtual ICollection<Director> Directors { get; set; } = new List<Director>();
    public virtual ICollection<Genre> Genres { get; set; } = new List<Genre>();
}