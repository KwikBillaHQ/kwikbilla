using System.ComponentModel;

namespace KwikBilla.Domain.Common.Enums
{
    public enum MainMenuItems
    {
        [Description("CREATE_INVOICE")]
        CreateInvoice = 1,
        [Description("MANAGE_ITEMS")]
        ManageItems = 2,
        [Description("MY_ITEMS")]
        MyItems
    }
}