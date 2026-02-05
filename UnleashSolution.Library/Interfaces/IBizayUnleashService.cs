using System;
using System.Collections.Generic;
using System.Text;

namespace UnleashSolution.Library.Interfaces
{
    public interface IBizayUnleashService
    {
        TValue GetValue<TValue>(string configuration) where TValue : class;
    }
}
