using Cie_co.Aplication.DTOs.Output;
using ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Infraestructure.Mappings
{
    public static class NumberRangeResponseMappings
    {
        public static NumberRangeResponseDto ToNumberRangeResponseDto(this NumberRangeResponse source)
        {
            if (source == null) return null;

            return new NumberRangeResponseDto
            {
                ResolutionNumber = source.ResolutionNumber,
                ResolutionDate = source.ResolutionDate,
                Prefix = source.Prefix,
                FromNumber = source.FromNumber,
                ToNumber = source.ToNumber,
                ValidDateFrom = source.ValidDateFrom,
                ValidDateTo = source.ValidDateTo,
                TechnicalKey = source.TechnicalKey
            };
        }

        public static NumberRangeResponseListDto ToNumberRangeResponseListDto(this NumberRangeResponseList source)
        {
            if (source == null) return null;

            return new NumberRangeResponseListDto
            {
                OperationCode = source.OperationCode,
                OperationDescription = source.OperationDescription,
                ResponseList = source.ResponseList?.Select(r => r.ToNumberRangeResponseDto()).ToList()
            };
        }
    }
}
