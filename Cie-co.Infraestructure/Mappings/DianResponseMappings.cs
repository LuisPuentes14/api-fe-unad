using Cie_co.Aplication.DTOs.Output;
using ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Infraestructure.Mappings
{
    public static class DianResponseMappings
    {
        public static DianResponseDto ToDianResponseDto(this DianResponse source)
        {
            if (source == null) return null;

            return new DianResponseDto
            {
                ErrorMessage = source.ErrorMessage?.ToList() ?? new List<string>(),
                IsValid = source.IsValid,
                StatusCode = source.StatusCode,
                StatusDescription = source.StatusDescription,
                StatusMessage = source.StatusMessage,
                XmlBase64Bytes = source.XmlBase64Bytes,
                XmlBytes = source.XmlBytes,
                XmlDocumentKey = source.XmlDocumentKey,
                XmlFileName = source.XmlFileName
            };
        }

        public static List<DianResponseDto> ToDianResponseDtoList(this DianResponse[] source)
        {
            return source?.Select(e => e.ToDianResponseDto()).ToList() ?? new List<DianResponseDto>();
        }

    }
}
