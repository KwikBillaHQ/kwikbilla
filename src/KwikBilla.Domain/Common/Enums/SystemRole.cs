using System.ComponentModel;

namespace KwikBilla.Domain.Common.Enums
{
    public enum SystemRole
    {
        [Description("Merchant")]
        Merchant = 1,
        [Description("SuperAdmin")]
        SuperAdmin = 99
    }
}