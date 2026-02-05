namespace ServiceBookingPlatform.Application.Interfaces
{
    public interface ICacheInvalidator
    {
        string[] CacheKeys { get; }
    }
}
