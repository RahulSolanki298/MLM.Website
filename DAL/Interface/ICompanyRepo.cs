using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interface
{
    public interface ICompanyRepo
    {
        public Task<Company> GetCompanyDetailById(int Id);

        public Task<Company> SaveCompany(Company company);

    }
}
