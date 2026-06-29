using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wazhechin.Model;

namespace Wazhechin.Desktop.DesignData;

public class MemberDesignData
{


    public MemberDesignData()
    {
        Entities = new ObservableCollection<Member>
        {
            new Member
            {
                Id = 1,
                NationalCode = "1234567890",
                FirstName = "علی",
                LastName = "محمدی",
                Mobile = "09123456789",
                MemberAddress = new MemberAddress
                {
                    City = "تهران",
                    Address = "خیابان ولیعصر، کوچه اول",
                    PostalCode = "1234567890"
                },
                Loans = new List<Loan>
                {
                   
                }
            },
            new Member
            {
                Id = 2,
                NationalCode = "0987654321",
                FirstName = "رضا",
                LastName = "رضایی",
                Mobile = "09198765432",
                MemberAddress = new MemberAddress
                {
                    City = "اصفهان",
                    Address = "خیابان چهارباغ، کوچه دوم",
                    PostalCode = "0987654321"
                },
                Loans = new List<Loan>
                {
                  
                }
            },
            new Member
            {
                Id = 3,
                NationalCode = "1122334455",
                FirstName = "محمد",
                LastName = "اکبری",
                Mobile = "09351122334",
                MemberAddress = new MemberAddress
                {
                    City = "شیراز",
                    Address = "خیابان زند، کوچه سوم",
                    PostalCode = "1122334455"
                },
                Loans = new List<Loan>()
            },
            new Member
            {
                Id = 4,
                NationalCode = "6677889900",
                FirstName = "حسین",
                LastName = "کریمی",
                Mobile = "09126677889",
                MemberAddress = new MemberAddress
                {
                    City = "مشهد",
                    Address = "خیابان امام رضا، کوچه چهارم",
                    PostalCode = "6677889900"
                },
                Loans = new List<Loan>
                {
             
                }
            },
            new Member
            {
                Id = 5,
                NationalCode = "2233445566",
                FirstName = "مهدی",
                LastName = "جعفری",
                Mobile = "09132233445",
                MemberAddress = new MemberAddress
                {
                    City = "تبریز",
                    Address = "خیابان آزادی، کوچه پنجم",
                    PostalCode = "2233445566"
                },
                Loans = new List<Loan>()
            },
            new Member
            {
                Id = 6,
                NationalCode = "3344556677",
                FirstName = "نیما",
                LastName = "یوسفی",
                Mobile = "09363344556",
                MemberAddress = new MemberAddress
                {
                    City = "کرج",
                    Address = "خیابان طالقانی، کوچه ششم",
                    PostalCode = "3344556677"
                },
                Loans = new List<Loan>
                {
                 
                }
            },
            new Member
            {
                Id = 7,
                NationalCode = "4455667788",
                FirstName = "امیر",
                LastName = "حسینی",
                Mobile = "09154455667",
                MemberAddress = new MemberAddress
                {
                    City = "قم",
                    Address = "خیابان صفاییه، کوچه هفتم",
                    PostalCode = "4455667788"
                },
                Loans = new List<Loan>()
            },
            new Member
            {
                Id = 8,
                NationalCode = "5566778899",
                FirstName = "کیانوش",
                LastName = "رستمی",
                Mobile = "09375566778",
                MemberAddress = new MemberAddress
                {
                    City = "رشت",
                    Address = "خیابان گلسار، کوچه هشتم",
                    PostalCode = "5566778899"
                },
                Loans = new List<Loan>
                {
                  
                }
            },
            new Member
            {
                Id = 9,
                NationalCode = "6677889012",
                FirstName = "بهرام",
                LastName = "شریفی",
                Mobile = "09166677889",
                MemberAddress = new MemberAddress
                {
                    City = "اهواز",
                    Address = "خیابان کیانپارس، کوچه نهم",
                    PostalCode = "6677889012"
                },
                Loans = new List<Loan>()
            },
            new Member
            {
                Id = 10,
                NationalCode = "7788990123",
                FirstName = "پارسا",
                LastName = "زارعی",
                Mobile = "09387788990",
                MemberAddress = new MemberAddress
                {
                    City = "یزد",
                    Address = "خیابان کاشانی، کوچه دهم",
                    PostalCode = "7788990123"
                },
                Loans = new List<Loan>
                {
                
                }
            }
        };
    }

    public ObservableCollection<Member> Entities { get; }
}
