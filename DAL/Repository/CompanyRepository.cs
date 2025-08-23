using DAL.Interface;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class CompanyRepository : ICompanyRepo
    {
        private readonly ICompanyRepo _companyRepo;
        public CompanyRepository(ICompanyRepo companyRepo) 
        {
            _companyRepo = companyRepo;
        
        }
        public async Task<Company> GetCompanyDetailById(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<Company> SaveCompany(Company company)
        {
            throw new NotImplementedException();
        }
    }
}
