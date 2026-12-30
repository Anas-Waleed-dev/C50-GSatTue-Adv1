using Adv_C__1.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_C__1.Constraints
{
    public class AuditRepository<T> where T : BaseEntity, IAuditable, new()
    {
        public T CreateAndAudit(int id)
        {
            T entity = new T(); 
            entity.Id = id;     
            entity.Audit();     
            return entity;
        }
    }
}
