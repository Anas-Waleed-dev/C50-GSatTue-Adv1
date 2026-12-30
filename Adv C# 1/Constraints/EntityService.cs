using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_C__1.Constraints
{
    public class EntityService<T> where T : BaseEntity
    {
        public void ShowId(T entity)
        {
            Console.WriteLine($"Entity Id : {entity.Id}");
        }
    }
}
