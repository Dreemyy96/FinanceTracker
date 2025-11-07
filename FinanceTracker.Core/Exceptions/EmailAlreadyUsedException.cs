using System;

namespace FinanceTracker.Core.Exceptions;

public class EmailAlreadyUsedException : Exception
{
    public EmailAlreadyUsedException(string message) : base(message)
    {
    }
}