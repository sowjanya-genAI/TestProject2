using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject2
{
    public class ObjectCreation<T>
    {
        public ObjectCreation(IPage page)
        {
            this._page = page;
        }
        private readonly IPage _page;
        //public Object<T> CreatePageObject(T Page)
        //{
        //    return new T(_page);
        //}
    }
}
