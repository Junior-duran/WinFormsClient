using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsViews.Models
{
    public class CitaEmailRequest
    {
        public string pacienteNombre { get; set; }
        public string pacienteApellido { get; set; }
        public string to { get; set; }               // email del paciente (también tu userId)
        public string fecha { get; set; }            // "yyyy-MM-dd"
        public string hora { get; set; }
    }
}
