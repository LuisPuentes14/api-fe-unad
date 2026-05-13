using Cie_co.Aplication.DTOs.Output;
using ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Infraestructure.Mappings
{
    public static class EventResponseMappings
    {
        public static EventResponseDto ToEventResponseDto(this EventResponse source)
        {
            if (source == null) return null;

            return new EventResponseDto
            {
                Code = source.Code,
                Message = source.Message,
                ValidationDate = source.ValidationDate,
                XmlBytesBase64 = source.XmlBytesBase64
            };
        }
    }
}
