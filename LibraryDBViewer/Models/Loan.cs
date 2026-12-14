using System;
using System.Collections.Generic;

namespace LibraryDBViewer.Models;

public partial class Loan
{
    public int Id { get; set; }

    public int BookId { get; set; }

    public int BorrowerId { get; set; }

    public DateOnly LoanDate { get; set; }

    public DateOnly? ReturnedDate { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual Borrower Borrower { get; set; } = null!;
}
