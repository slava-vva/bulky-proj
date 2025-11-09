using Azure.Messaging;
using BulkyWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace BulkyWeb.Controllers
{
    public class DIController : Controller
    {
        private readonly ITransientService _transientService1;
        private readonly ITransientService _transientService2;
        private readonly IScopeService _scopeService1;
        private readonly IScopeService _scopeService2;
        private readonly ISingletonService _singletonService1;
        private readonly ISingletonService _singletonService2;
        public DIController(ITransientService transientService1, ITransientService transientService2, 
            ISingletonService singletonService1, ISingletonService singletonService2,
            IScopeService scopeService1, IScopeService scopeService2)
        {
            _scopeService1 = scopeService1;
            _scopeService2 = scopeService2;
            _transientService1 = transientService1;
            _transientService2 = transientService2;
            _singletonService1 = singletonService1;
            _singletonService2 = singletonService2;
        }
        public IActionResult Index()
        {
            StringBuilder messgae = new StringBuilder();
            messgae.AppendLine($"Transient 1: {_transientService1.GetGuid()}");
            messgae.AppendLine($"Transient 2: {_transientService2.GetGuid()}");
            messgae.AppendLine("");
            messgae.AppendLine($"Scope 1: {_scopeService1.GetGuid()}");
            messgae.AppendLine($"Scope 2: {_scopeService2.GetGuid()}");
            messgae.AppendLine("");
            messgae.AppendLine($"Singleton 1: {_singletonService1.GetGuid()}");
            messgae.AppendLine($"Singleton 2: {_singletonService2.GetGuid()}");

            return Ok(messgae.ToString());
        }

    }
}
