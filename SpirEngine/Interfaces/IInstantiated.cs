using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpirEngine.Interfaces;

public interface IInstantiated
{
    Guid InstanceId { get; }
}
