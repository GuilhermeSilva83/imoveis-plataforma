using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Domain.Seedwork
{
    public interface IEntity<TId> : IEntity
    {
        TId Id { get; set; }
    }
}
