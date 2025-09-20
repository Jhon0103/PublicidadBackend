using AutoMapper;
using Entity;
using DTO;

namespace WebApiSeguridad
{
    public class AutomapperHelper : Profile
    {
        public AutomapperHelper()
        {
            //var config = new MapperConfiguration(cfg =>cfg.CreateMap< Aplicativo, WebApiVersion  Aplicativo>());
            CreateMap<UsuarioBE, UsuarioDTO>().ReverseMap();
            CreateMap<UsuarioBE, UsuarioLoginDTO>().ReverseMap();
            CreateMap<ModuloBE, ModuloDTO>().ReverseMap();

            CreateMap<SolicitudBE, SolicitudDTO>().ReverseMap();
            CreateMap<tipoSolicitudBE, tipoSolicitudDTO>().ReverseMap();
            CreateMap<RegistroUsuarioBE, RegistroUsuarioDTO>().ReverseMap();
            CreateMap<SolicitudDashboardBE, SolicitudDashboardDTO>().ReverseMap();
            CreateMap<SolicitudPorTipoBE, SolicitudPorTipoDTO>().ReverseMap();
            CreateMap<SolicitudPorFechaBE, SolicitudPorFechaDTO>().ReverseMap();
        }

    }
}
