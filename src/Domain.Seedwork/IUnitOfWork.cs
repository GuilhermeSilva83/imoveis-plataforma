using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Seedwork
{
    public interface IUnitOfWork
    {
        void Commit();
    }
}
