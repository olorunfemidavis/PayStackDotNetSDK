using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebFormsSample.Helpers
{
    public class Credential
    {
         public static string Key = Environment.GetEnvironmentVariable("paystack_test");
    }
}