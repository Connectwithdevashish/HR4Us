namespace HR4Us.AuthApi.Helper.HandleException;

public class ControllerException(string message) : Exception(message)
{
}
