using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping_system_project.Core
{
    public interface IAction
    {
        void Execute();
        void Undo();
    }
}
