using DInevora.Services.Interface;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Implementation
{
    public class QrTokenService : IQrTokenService
    {
        public Guid GenerateToken() => Guid.NewGuid();

        public byte[] GenerateQrPng(string url)
        {
            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
            using var qr = new PngByteQRCode(data);
            return qr.GetGraphic(20);
        }

        public string BuildMenuUrl(string baseUrl, Guid token) =>
            $"{baseUrl.TrimEnd('/')}/menu/{token}";
    }
}
