using Mapster;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Common.Mapping
{
    public static class MapsterConfig
    {
        public static TypeAdapterConfig Configure()
        {
            var config = TypeAdapterConfig.GlobalSettings;

            return config;
        }
    }
}
