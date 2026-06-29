using Wazhechin.Common;
using Wazhechin.Model;

namespace Wazhechin.Data.Repositories.Interfaces;

public interface ILoanRepository
{
    /// <summary>
    /// Creates a new loan record for a borrowed book.
    /// </summary>
    /// <param name="loan">The loan data to be saved.</param>
    /// <returns>A result indicating success or failure.</returns>
    Task<Result> NewAsync(Loan loan);

    /// <summary>
    /// Marks a loan as returned by updating the return date.
    /// </summary>
    /// <param name="loanId">The unique ID of the loan.</param>
    /// <returns>A result indicating success or failure.</returns>
    Task<Result> ReturnAsync(int loanId);

    /// <summary>
    /// Renews an existing loan by extending its duration.
    /// </summary>
    /// <param name="loanId">The unique ID of the loan.</param>
    /// <returns>A result indicating success or failure.</returns>
    Task<Result> RenewAsync(int loanId);

    /// <summary>
    /// Retrieves all loan records, including both active and returned ones.
    /// </summary>
    /// <returns>A result containing a list of all loan records.</returns>
    Task<Result<IEnumerable<Loan>>> GetAllAsync();

    /// <summary>
    /// Retrieves a specific loan by its unique ID.
    /// </summary>
    /// <param name="loanId">The loan's unique ID.</param>
    /// <returns>A result containing the loan if found; otherwise, null.</returns>
    Task<Result<Loan?>> GetByIdAsync(int loanId);

    /// <summary>
    /// Retrieves all active (not returned) loans for a specific member.
    /// </summary>
    /// <param name="memberId">The unique ID of the member.</param>
    /// <returns>A result containing a list of open loans for the member.</returns>
    Task<Result<IEnumerable<Loan>>> GetOpenLoansByMemberIdAsync(int memberId);

    /// <summary>
    /// Retrieves all active (not returned) loans for a specific book.
    /// </summary>
    /// <param name="bookId">The unique ID of the book.</param>
    /// <returns>A result containing a list of open loans for the book.</returns>
    Task<Result<IEnumerable<Loan>>> GetOpenLoansByBookIdAsync(int bookId);

    /// <summary>
    /// Refreshes the loan repository (e.g., after external data changes).
    /// </summary>
    /// <returns>A result indicating completion of the refresh operation.</returns>
    Task<Result> RefreshAsync();

    /// <summary>
    /// Synchronizes the loans for a specific member based on the provided list.
    /// <para> - Loans currently in the database but NOT in the provided list will be marked as returned (by setting ReturnDate).</para>
    /// <para> - Loans present in the provided list but NOT in the database will be added as new loans.</para>
    /// <para> - Loans present in both the database and the list and not yet returned will be left unchanged.</para>
    /// </summary>
    /// <param name="loans">The collection of loan entities to synchronize for the member.</param>
    /// <param name="memberId"> The unique ID of the member whose loans are being synchronized. </param>
    /// <returns>A result indicating success or failure of the synchronization.</returns>
    Task<Result> UpdateLoanByMemberAsync(int memberId,IEnumerable<Loan> loans);
}