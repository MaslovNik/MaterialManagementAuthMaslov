using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(MaterialManagementAuth.Startup))]
namespace MaterialManagementAuth
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
