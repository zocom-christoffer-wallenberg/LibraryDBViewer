using System;
using System.Collections.Generic;

namespace LibraryDBViewer.Models;

public partial class Book
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public int? PublishedYear { get; set; }

    public int AuthorId { get; set; }

    public virtual Author Author { get; set; } = null!;

    public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();

    public virtual ICollection<Genre> Genres { get; set; } = new List<Genre>();
}
