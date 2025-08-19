using System;

namespace LazyLearn.DataLayer.Utilities.Generators
{
    public static class UniqCodeGenerator
    {
        public static string GetActiveCode()
        {
            return Guid.NewGuid().ToString().Replace("-", "");
        }
        public static string GetAvatarName()
        {
            return Guid.NewGuid().ToString().Replace("-", "");
        }
        public static string GetFileName()
        {
            return Guid.NewGuid().ToString().Replace("-", "");
        }

    }
}
