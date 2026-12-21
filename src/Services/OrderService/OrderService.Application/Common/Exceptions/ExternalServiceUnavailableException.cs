namespace OrderService.Application.Common.Exceptions;

public class ExternalServiceUnavailableException : Exception
{
    public ExternalServiceUnavailableException(string serviceName, Exception? inner = null)
        : base($"The {serviceName} service is currently unavailable. Please try again later.", inner) { }
}