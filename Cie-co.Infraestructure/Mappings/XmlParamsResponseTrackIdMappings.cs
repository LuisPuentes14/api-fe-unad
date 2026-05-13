using Cie_co.Aplication.DTOs.Output;
using ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Infraestructure.Mappings
{
    public static class XmlParamsResponseTrackIdMappings
    {
        public static XmlParamsResponseTrackIdDto ToXmlParamsResponseTrackIdDto(this XmlParamsResponseTrackId source)
        {
            if (source == null) return null;

            return new XmlParamsResponseTrackIdDto
            {
                DocumentKey = source.DocumentKey,
                ProcessedMessage = source.ProcessedMessage,
                SenderCode = source.SenderCode,
                Success = source.Success,
                XmlFileName = source.XmlFileName
            };
        }

        public static List<XmlParamsResponseTrackIdDto> ToXmlParamsResponseTrackIdDtoList(this XmlParamsResponseTrackId[] source)
        {
            return source?.Select(e => e.ToXmlParamsResponseTrackIdDto()).ToList() ?? new List<XmlParamsResponseTrackIdDto>();
        }


    }
}
