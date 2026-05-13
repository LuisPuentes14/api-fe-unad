using Cie_co.Aplication.DTOs.Output;
using ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Infraestructure.Mappings
{
    public static class UploadDocumentResponseMappings
    {
        public static UploadDocumentResponseDto ToUploadDocumentResponseDto(this UploadDocumentResponse source)
        {
            if (source == null) return null;

            return new UploadDocumentResponseDto
            {
                ZipKey = source.ZipKey,
                ErrorMessageList = source.ErrorMessageList.ToXmlParamsResponseTrackIdDtoList()
            };
        }
    }
}
