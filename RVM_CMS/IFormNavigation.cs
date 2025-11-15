using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RVM_CMS
{
    public interface IFormNavigation
    {
        Form NextForm { get; }
    }
}