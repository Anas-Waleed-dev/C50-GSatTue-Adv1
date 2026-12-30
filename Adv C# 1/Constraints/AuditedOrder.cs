using Adv_C__1.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_C__1.Constraints
{
    public class AuditedOrder : BaseEntity,IAuditable
    {
        public AuditedOrder() { }
        public void Audit()=> Console.WriteLine($"Auditing Order :{Id}");

    }
}
