using System.Text.Json;

namespace KhungHinh.Services;

public sealed class CartSession
{
    private const string SessionKey = "cart";
    public const int MaxQuantity = 99;

    public CartState Read(ISession session)
    {
        var value = session.GetString(SessionKey);
        return value is null ? new(Guid.NewGuid(), [], null) : JsonSerializer.Deserialize<CartState>(value)!;
    }

    public void Save(ISession session, CartState cart) => session.SetString(SessionKey, JsonSerializer.Serialize(cart));

    public void Change(ISession session, int movieId, int quantity, bool add)
    {
        var cart = Read(session);
        int previous = cart.Quantities.GetValueOrDefault(movieId);
        int next = add ? Math.Min(MaxQuantity, previous + quantity) : quantity;
        if (next == previous) return;

        if (next == 0) cart.Quantities.Remove(movieId);
        else cart.Quantities[movieId] = next;
        Save(session, cart with { CheckoutKey = Guid.NewGuid() });
    }

    public void Complete(ISession session, Guid purchasedKey)
    {
        var current = Read(session);
        Save(session, current.CheckoutKey == purchasedKey
            ? new(Guid.NewGuid(), [], purchasedKey)
            : current with { LastOrder = purchasedKey });
    }
}

public sealed record CartState(Guid CheckoutKey, Dictionary<int, int> Quantities, Guid? LastOrder);
