using JetBrains.Annotations;

namespace TaskManager.Domain;

/// <summary>Значення приходять від клієнтів і з бази, тому в коді їх можуть не згадувати.</summary>
[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public enum Priority
{
    Low = 0,
    Normal = 1,
    High = 2,
}
