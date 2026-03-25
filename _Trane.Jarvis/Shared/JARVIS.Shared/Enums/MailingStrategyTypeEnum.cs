using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Enums
{
    public enum MailingStrategyTypeEnum
    {
        Html,
    HtmlWithPdf,
    PlainText,
    PlainTextWithPdf
    }

    public enum MailingFormatTypeEnum
    {
        ComputerMissingPO,
        ComputerMissingAnnex,
        ComputerContractExpiring,
        AccessoryMissingInvoice,
        AccessoryMissingCPO,
        UserDeactivationAlert
    }
}
