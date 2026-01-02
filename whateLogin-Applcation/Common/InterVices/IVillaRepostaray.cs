using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using whateLogin.domain.entites;

namespace whateLogin_Applcation.Common.InterVices
{
    public interface IVillaRepostaray
    {
        IEnumerable<Villa> GetAll(Expression<Func<Villa , bool>>? filter = null , string? incloudproperties = null);
        Villa Get(Expression<Func<Villa, bool>>? filter , string? incloudproperties = null);
        void Add(Villa Entity);
        void  Updete(Villa Entity);
        void Remove(Villa Entity);
        void Save();



    }
}
