using TransactionAggregator.Domain.Entities;
using TransactionAggregator.Domain.Enums;

namespace TransactionAggregator.Domain.Services;

public static class CustomerExternalIdResolver
{
    public static string? Resolve(Customer customer, DataSourceName source) => source switch
    {
        DataSourceName.NedBank      => customer.NedBankCustomerId,
        DataSourceName.FNB          => customer.FnbCustomerId,
        DataSourceName.StandardBank => customer.StandardBankCustomerId,
        DataSourceName.Absa         => customer.AbsaCustomerId,
        _                           => null
    };
}
