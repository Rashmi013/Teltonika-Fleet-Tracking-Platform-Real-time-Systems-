using Fleet.Domain;

namespace Fleet.Infrastructure;

public interface IGpsRepository
{
	Task InsertAsync(GpsRecord record);
}