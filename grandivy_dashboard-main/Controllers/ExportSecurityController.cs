using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

using Grandivydashboard.Data;

namespace Grandivydashboard.Controllers
{
    public partial class ExportSecurityController : ExportController
    {
        private readonly SecurityContext context;
        private readonly SecurityService service;

        public ExportSecurityController(SecurityContext context, SecurityService service)
        {
            this.service = service;
            this.context = context;
        }
    }
}
