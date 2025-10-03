using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface__shallow_and_deep_copy_Assignment05.Question02
{
    internal class BasicAuthenticationService: IAuthenticationService
    {
        public string[] usernames = { "Ahmed", "Ali", "Omar" };
        public string[] passwords = { "123", "456", "789" };
        public string[] roles = { "Admin", "User", "Guest" };

        public bool AuthenticateUser(string username,string password)
        {
            if(!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
            {
                for(int i=0;i<usernames.Length;i++)
                {
                    if(usernames[i]==username && passwords[i]==password)
                    {
                        return true;
                    }
                }
                return false;
            }
            else
            {
                return false;
            }
        }
        public bool AuthorizeUser(string username,string role)
        {
            if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(role))
            {   
                int i = Array.IndexOf(usernames, username);
               
                    if (i>0 && roles[i] == role)
                    {
                        return true;
                    }
                
                return false;
            }
            else
            {
                return false;
            }
        }
    }
}
