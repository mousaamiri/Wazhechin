using Microsoft.EntityFrameworkCore;
using Wazhechin.Common;
using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Data.Repositories.UnitOfWork;
using Wazhechin.Model;
using Wazhechin.Service.Base;
using Wazhechin.Service.Interface;

namespace Wazhechin.Service.Implement;

public class MemberService(IUnitOfWork uof) :ServiceBase<Member,IMemberRepository>(uof), IMemberService
{
    public override Task<Member?> GetByIdAsync(int id) 
        => Repo.GetByIdAsync(id,x
            =>x.Include(x=>x.Loans.Where(t=>t.ReturnDate==null))
                .ThenInclude(l=>l.Book)
                .Include(m=>m.MemberAddress));

    public async Task<Result> LendBookAsync(int memberId, int bookId)
    {
        if (memberId <= 0 || bookId <= 0)
            return Result.Failure("شناسه عضو یا کتاب نامعتبر است.");

        return await Repo.LendBookAsync(memberId, bookId);
    }

    public async Task<Result> ReturnBookAsync(int memberId, int bookId)
    {
        if (memberId <= 0 || bookId <= 0)
            return Result.Failure("شناسه عضو یا کتاب نامعتبر است.");

        return await Repo.ReturnBookAsync(memberId, bookId);
    }

    public async Task<IEnumerable<Book>> GetAllBooksAsync(int memberId)
    {
        if (memberId <= 0)
            return new List<Book>();

        return await Repo.GetAllBooksAsync(memberId);
    }

    public async Task<Result> HasActiveLoansAsync(int memberId) 
        => await Repo.HasActiveLoansAsync(memberId);

    public override async Task<Result> DeleteAsync(int id)
    {
        if ((await HasActiveLoansAsync(id)).IsSuccess)
            return Result.Failure("این کاربر تعدادی امانت فعال دارد. امانت ها را برگردانید. و سپس تلاش کنید.");
        return await base.DeleteAsync(id);
    }

    public override async Task<Result> CreateAsync(Member? entity)
    {
        if (entity == null)
            return Result.Failure("کتابی برای ویرایش انتخاب نشده است.");

        if (entity.Id < 0)
            return Result.Failure("شناسه کتاب نامعتبر است.");
        
        // var loanRepo = uof.GetCustomRepository<ILoanRepository>();
        // var result = await loanRepo.UpdateLoanByMemberAsync(entity.Id,entity.Loans);
        // if (!result.IsSuccess)
        //     return Result.Failure(result.Message);
        foreach (var loan in entity.Loans)
        {
            loan.Member = null;
            loan.Book = null;
        }
        return await base.CreateAsync(entity);
    }

    public override async Task<Result> UpdateAsync(Member? entity)
    {
        if (entity == null)
            return Result.Failure("کتابی برای ویرایش انتخاب نشده است.");

        if (entity.Id <= 0)
            return Result.Failure("شناسه کتاب نامعتبر است.");
        
        var loanRepo = uof.GetCustomRepository<ILoanRepository>();
        var result = await loanRepo.UpdateLoanByMemberAsync(entity.Id,entity.Loans);
        if (!result.IsSuccess)
            return Result.Failure(result.Message);
                
        return await base.UpdateAsync(entity);
    }
    
}