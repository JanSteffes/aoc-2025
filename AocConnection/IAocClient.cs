namespace AocConnection;

public interface IAocClient
{
    Task<ClientResponse> GetPuzzleInput(int dayNumber);
}
