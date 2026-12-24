using GreenCycle.Domain.Common;

namespace GreenCycle.Domain.Entities;

public sealed class Zone : Entity<Guid>
{
    public string Code { get; private set; }
    public string Name { get; private set; }

    private Zone() { Code = string.Empty; Name = string.Empty; }

    public Zone(Guid id, string code, string name)
    {
        if (id == Guid.Empty) throw new ArgumentException("Id is required.", nameof(id));
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Zone code is required.", nameof(code));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Zone name is required.", nameof(name));

        Id = id;
        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
    }
}