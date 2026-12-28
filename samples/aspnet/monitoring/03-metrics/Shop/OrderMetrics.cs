using System.Diagnostics.Metrics;

namespace Shop;

// Усі власні метрики магазину в одному місці.
public sealed class OrderMetrics
{
    public const string MeterName = "Shop.Orders";

    private readonly Counter<long> _created;
    private readonly UpDownCounter<int> _active;
    private readonly Histogram<double> _duration;
    private readonly Histogram<double> _value;
    private readonly Gauge<int> _discount;
    private long _processed;

    public OrderMetrics(IMeterFactory factory, OrderQueue queue)
    {
        var meter = factory.Create(MeterName);

        // Counter: лише росте.
        _created = meter.CreateCounter<long>(
            "shop.orders.created", "{order}", "Скільки замовлень прийнято");

        // UpDownCounter: росте і спадає.
        _active = meter.CreateUpDownCounter<int>(
            "shop.orders.active", "{order}", "Скільки замовлень обробляється зараз");

        // Histogram: розподіл значень. Межі кошиків радимо тому, хто збиратиме метрику.
        _duration = meter.CreateHistogram<double>(
            "shop.order.duration", "s", "Час обробки замовлення",
            advice: new InstrumentAdvice<double>
            {
                HistogramBucketBoundaries = [0.025, 0.05, 0.1, 0.2, 0.3, 0.5, 1],
            });

        _value = meter.CreateHistogram<double>("shop.order.value", "{UAH}", "Сума замовлення");

        // Gauge: останнє значення, яке записали в момент зміни.
        _discount = meter.CreateGauge<int>("shop.discount", "%", "Поточна знижка");

        // ObservableGauge: значення читають, коли його хтось питає.
        meter.CreateObservableGauge("shop.queue.length", () => queue.Length, "{order}", "Замовлення в черзі");

        // ObservableCounter: лічильник, який уже веде сам застосунок.
        meter.CreateObservableCounter(
            "shop.orders.processed", () => Interlocked.Read(ref _processed), "{order}", "Скільки замовлень оброблено");
    }

    public void Created(Order order, bool tagUser)
    {
        var payment = new KeyValuePair<string, object?>("payment.method", order.Payment);

        if (tagUser)
        {
            // Так робити не можна: кожен покупець створює окремий ряд даних.
            _created.Add(1, payment, new KeyValuePair<string, object?>("user.id", order.UserId));
        }
        else
        {
            _created.Add(1, payment);
        }

        _value.Record(order.Total);
    }

    public void Started() => _active.Add(1);

    public void Finished(TimeSpan duration)
    {
        _active.Add(-1);
        _duration.Record(duration.TotalSeconds);
        Interlocked.Increment(ref _processed);
    }

    public void DiscountChanged(int percent) => _discount.Record(percent);
}
