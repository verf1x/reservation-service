using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ReservationService.Domain.Events;

namespace ReservationService.Infrastructure.Postgres.Configurations;

public class EventInfoConverter : ValueConverter<IEventInfo, string>
{
    public EventInfoConverter() : base(i => InfoToString(i), s => StringToInfo(s))
    {
    }

    private static string InfoToString(IEventInfo info) => info switch
    {
        ConcertInfo concert => $"Concert:{concert.Performer}",
        ConferenceInfo conference => $"Conference:{conference.Speaker}|{conference.Topic}",
        OnlineInfo online => $"Online:{online.Url}",
        _ => throw new NotSupportedException("Unknown event info type")
    };

    private static IEventInfo StringToInfo(string info)
    {
        var parts = info.Split(':', 2);
        var type = parts[0];
        var data = parts[1];

        return type switch
        {
            "Concert" => new ConcertInfo(data),
            "Conference" => new ConferenceInfo(data.Split('|')[0], data.Split('|')[1]),
            "Online" => new OnlineInfo(data),
            _ => throw new NotSupportedException("Unknown event info type")
        };
    }
}