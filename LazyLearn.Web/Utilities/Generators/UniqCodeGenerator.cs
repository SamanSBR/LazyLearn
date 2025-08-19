using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LazyLearn.Web.Utilities.Generators
{
    public static class UniqCodeGenerator
    {
        public static string GetActiveCode()
        {
            return Guid.NewGuid().ToString().Replace("-", "");
        }
    }
}
