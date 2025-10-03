namespace Interface__shallow_and_deep_copy_Assignment05.Question02
{
    internal interface IAuthenticationService
    {
        bool AuthenticateUser(string username,string password);
        bool AuthorizeUser(string username,string role);
    }
}
