using System;

namespace FinanceTracker.Core.Exceptions;

public class UserNotFoundException : Exception
{
    public  UserNotFoundException() { }
    public UserNotFoundException(string message) : base(message) { }
}