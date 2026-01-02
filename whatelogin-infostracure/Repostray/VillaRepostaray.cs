using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using whateLogin.domain.entites;
using whateLogin_Applcation.Common.InterVices;
using whatelogin_infostracure.Data;

namespace whatelogin_infostracure.Repostray
{
    public class VillaRepostaray : IVillaRepostaray
    {
        private readonly ApplectaionDBContext _db;
        public VillaRepostaray(ApplectaionDBContext db)
        {
            _db = db;
        }
        public void Add(Villa Entity)
        {
            _db.Add(Entity);
        }

        public Villa Get(Expression<Func<Villa, bool>>? filter, string? incloudproperties = null)
        {
            IQueryable<Villa> query = _db.Set<Villa>();
            if (filter != null)
            {
                query = query.Where(filter);
            }
            if (!string.IsNullOrEmpty(incloudproperties))
            {
                foreach (var incloudprop in incloudproperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(incloudprop);
                }
            }
            return query.FirstOrDefault();
        }

        public IEnumerable<Villa> GetAll(Expression<Func<Villa, bool>>? filter = null, string? incloudproperties = null)
        {
            IQueryable<Villa> query = _db.Set<Villa>();
            if (filter != null)
            {
                query = query.Where(filter);
            }
            if (!string.IsNullOrEmpty(incloudproperties))
            {
                foreach (var incloudprop in incloudproperties.Split(new char[] {','}, StringSplitOptions.RemoveEmptyEntries)) 
                { 
                    query = query.Include(incloudprop);
                }
            }
            return query.ToList();
        }

        public void Remove(Villa Entity)
        {
            _db.Remove(Entity);
        }

        public void Save()
        {
            _db.SaveChanges();
        }

        public void Updete(Villa Entity)
        {
            _db.villas.Update(Entity);
        }
    }
}
