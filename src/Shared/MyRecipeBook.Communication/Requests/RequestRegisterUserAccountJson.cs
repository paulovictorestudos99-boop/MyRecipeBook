namespace MyRecipeBook.Communication.Requests;

public class RequestRegisterUserAccountJson
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Passorword { get; set; } = string.Empty;
}
