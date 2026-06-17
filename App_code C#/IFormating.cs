using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace Lab3
{
    public interface IFormating
    {
        string Header {  get; }
        TableRow GetTableHeader();
        TableRow GetTableRow();
    }
}
