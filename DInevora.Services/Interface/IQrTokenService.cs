using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Interface
{
    public interface IQrTokenService
    {
        Guid GenerateToken();
        byte[] GenerateQrPng(string url);
        string BuildMenuUrl(string baseUrl, Guid token);
    }
}
