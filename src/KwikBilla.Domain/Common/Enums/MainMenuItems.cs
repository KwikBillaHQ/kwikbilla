using System.ComponentModel;

namespace KwikBilla.Domain.Common.Enums
{
    public enum MainMenuItems
    {
        [Description("CREATE_INVOICE")]
        CreateInvoice = 1,
        [Description("ADD_ITEM")]
        AddItem,
        [Description("MY_ITEMS")]
        MyItems
    }
}