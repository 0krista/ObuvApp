using ObuvApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObuvApp
{
    internal class Context
    {
        private static ShoessEntities context;
        public static ShoessEntities GetContext()
        {
            if (context == null)
                context = new ShoessEntities();
            return context;
        }
    }
}
