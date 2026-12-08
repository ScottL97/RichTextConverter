using System;

namespace RichTextConverter;

public class RichTextException : Exception
{
    private readonly string _errorMessage;
    private readonly string _errorText;
    private const int ErrorTextMaxLength = 30;

    public RichTextException(string message, string errorText = "") : base(message)
    {
        _errorMessage = message;
        _errorText = errorText;
    }

    public override string ToString()
    {
        if (_errorText.Length > ErrorTextMaxLength)
        {
            return _errorMessage + " - [" + _errorText[..ErrorTextMaxLength] + "...]";
        }
        return _errorMessage + " - [" + _errorText + "]";
    }
}