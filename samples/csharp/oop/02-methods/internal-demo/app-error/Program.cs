using Bank.Core;

Account account = new Account();
Console.WriteLine(account.auditNumber);   // internal-поле з іншої збірки
AuditLog.Write("прямий запис");           // internal-тип з іншої збірки
